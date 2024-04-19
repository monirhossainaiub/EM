import { ListService, PagedResultDto } from '@abp/ng.core';
import { Component, OnInit } from '@angular/core';

import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { NgbDateNativeAdapter, NgbDateAdapter } from '@ng-bootstrap/ng-bootstrap';
import { ConfirmationService, Confirmation } from '@abp/ng.theme.shared';
import { GroupDto, GroupService } from '@proxy/groups';


@Component({
  selector: 'app-group',
  templateUrl: './group.component.html',
  styleUrl: './group.component.scss',
  providers: [ListService, { provide: NgbDateAdapter, useClass: NgbDateNativeAdapter }],
})
export class GroupComponent implements OnInit {
  groups = { items: [], totalCount: 0 } as PagedResultDto<GroupDto>;

  selectedGroup = {} as GroupDto; // declare selectedGroup

  form: FormGroup;

  isModalOpen = false;

  constructor(
    public readonly list: ListService,
    private groupService: GroupService,
    private fb: FormBuilder,
    private confirmation: ConfirmationService // inject the ConfirmationService
  ) {}  

  ngOnInit() {
    const groupStreamCreator = (query) => this.groupService.getList(query);

    this.list.hookToQuery(groupStreamCreator).subscribe((response) => {
      this.groups = response;
      console.log(this.groups)
    });
  }

  createGroup() {
    this.selectedGroup= {} as GroupDto; // reset the selected group
    this.buildForm();
    this.isModalOpen = true;
  }

  editGroup(id: string) {
    this.groupService.get(id).subscribe((group) => {
      this.selectedGroup = group;
      this.buildForm();
      this.isModalOpen = true;
    });
  }

  buildForm(){
    this.form = this.fb.group({
      name: [this.selectedGroup?.name || '', [Validators.required, Validators.maxLength(50)]]
    });
  }

   // change the save method
   save() {
    if (this.form.invalid) {
      return;
    }

    const request = this.selectedGroup.id
      ? this.groupService.update(this.selectedGroup.id, this.form.value)
      : this.groupService.create(this.form.value);

    request.subscribe(() => {
      this.isModalOpen = false;
      this.form.reset();
      this.list.get();
    });
  }

  delete(id: string) {
    this.confirmation.warn('::AreYouSureToDelete', '::AreYouSure').subscribe((status) => {
      if (status === Confirmation.Status.confirm) {
        this.groupService.delete(id).subscribe(() => this.list.get());
      }
    });
  }

}
