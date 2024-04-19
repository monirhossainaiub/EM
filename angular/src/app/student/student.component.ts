import { ListService, PagedResultDto } from '@abp/ng.core';
import { Component, OnInit } from '@angular/core';
import { StudentService, StudentDto } from '@proxy/students';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { NgbDateNativeAdapter, NgbDateAdapter } from '@ng-bootstrap/ng-bootstrap';
import { ConfirmationService, Confirmation } from '@abp/ng.theme.shared';
import { genderOptions } from '@proxy/enums';


@Component({
  selector: 'app-student',
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.scss'],
  providers: [ListService, { provide: NgbDateAdapter, useClass: NgbDateNativeAdapter }],
})
export class StudentComponent implements OnInit {
  student = { items: [], totalCount: 0 } as PagedResultDto<StudentDto>;

  selectedStudent = {} as StudentDto; // declare selectedStudent

  form: FormGroup;

  genders = genderOptions;

  isModalOpen = false;

  constructor(
    public readonly list: ListService,
    private studentService: StudentService,
    private fb: FormBuilder,
    private confirmation: ConfirmationService // inject the ConfirmationService
  ) {}  

  ngOnInit() {
    const studentStreamCreator = (query) => this.studentService.getList(query);

    this.list.hookToQuery(studentStreamCreator).subscribe((response) => {
      this.student = response;
    });
  }

  createStudent() {
    this.selectedStudent = {} as StudentDto; // reset the selected student
    this.buildForm();
    this.isModalOpen = true;
  }

  // Add editStudent method
  editStudent(id: string) {
    this.studentService.get(id).subscribe((student) => {
      this.selectedStudent = student;
      this.buildForm();
      this.isModalOpen = true;
    });
  }

  buildForm() {
    this.form = this.fb.group({
      name: [this.selectedStudent?.name || '', Validators.required],
      rollNumber: [this.selectedStudent?.rollNumber || null, Validators.required],
      dateOfBirth: [this.selectedStudent?.dateOfBirth ? new Date(this.selectedStudent.dateOfBirth) : null, Validators.required],
      contactNumber: [this.selectedStudent?.contactNumber || ''],
      address: [this.selectedStudent?.address || ''],
      email: [this.selectedStudent?.email || ''],
      gender: [this.selectedStudent?.gender || null, Validators.required],
      enrollmentDate: [this.selectedStudent?.enrollmentDate || ''],
      grade: [this.selectedStudent?.grade || null]
    });
  }

  // change the save method
  save() {
    if (this.form.invalid) {
      return;
    }

    const request = this.selectedStudent.id
      ? this.studentService.update(this.selectedStudent.id, this.form.value)
      : this.studentService.create(this.form.value);

    request.subscribe(() => {
      this.isModalOpen = false;
      this.form.reset();
      this.list.get();
    });
  }

  // Add a delete method
  delete(id: string) {
    this.confirmation.warn('::AreYouSureToDelete', '::AreYouSure').subscribe((status) => {
      if (status === Confirmation.Status.confirm) {
        this.studentService.delete(id).subscribe(() => this.list.get());
      }
    });
  }
}
