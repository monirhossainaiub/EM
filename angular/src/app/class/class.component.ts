import { ListService, PagedResultDto } from '@abp/ng.core';
import { Component, OnInit } from '@angular/core';

import { FormBuilder, Validators, FormGroup } from '@angular/forms';
import { NgbDateNativeAdapter, NgbDateAdapter } from '@ng-bootstrap/ng-bootstrap';
import { ConfirmationService, Confirmation } from '@abp/ng.theme.shared';
import { ClassDto, ClassService } from '@proxy/classes';


@Component({
  selector: 'app-class',
  templateUrl: './class.component.html',
  styleUrl: './class.component.scss',
  providers: [ListService, { provide: NgbDateAdapter, useClass: NgbDateNativeAdapter }]
})
export class ClassComponent implements OnInit {
  classes = { items: [], totalCount: 0 } as PagedResultDto<ClassDto>;

  selectedClass = {} as ClassDto; // declare selectedClass

  form: FormGroup;

  isModalOpen = false;

  constructor(
    public readonly list: ListService,
    private classService: ClassService,
    private fb: FormBuilder,
    private confirmation: ConfirmationService // inject the ConfirmationService
  ) {}  

  ngOnInit() {
    const classStreamCreator = (query) => this.classService.getList(query);

    this.list.hookToQuery(classStreamCreator).subscribe((response) => {
      this.classes = response;
    });
  }

  createClass() {
    this.selectedClass= {} as ClassDto; // reset the selected group
    this.buildForm();
    this.isModalOpen = true;
  }

  editClass(id: string) {
    this.classService.get(id).subscribe((cls) => {
      this.selectedClass = cls;
      this.buildForm();
      this.isModalOpen = true;
    });
  }

  buildForm(){
    this.form = this.fb.group({
      name: [this.selectedClass?.name || '', [Validators.required, Validators.maxLength(100)]]
    });
  }

   // change the save method
   save() {
    if (this.form.invalid) {
      return;
    }

    const request = this.selectedClass.id
      ? this.classService.update(this.selectedClass.id, this.form.value)
      : this.classService.create(this.form.value);

    request.subscribe(() => {
      this.isModalOpen = false;
      this.form.reset();
      this.list.get();
    });
  }

  delete(id: string) {
    this.confirmation.warn('::AreYouSureToDelete', '::AreYouSure').subscribe((status) => {
      if (status === Confirmation.Status.confirm) {
        this.classService.delete(id).subscribe(() => this.list.get());
      }
    });
  }

}
