import { ListService, PagedResultDto } from '@abp/ng.core';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { NgbDateNativeAdapter, NgbDateAdapter } from '@ng-bootstrap/ng-bootstrap';
import { ClassGroupDto, ClassGroupInputDto, ClassService } from '@proxy/classes';

@Component({
  selector: 'app-class-group-mapper',
  templateUrl: './class-group-mapper.component.html',
  styleUrls: ['./class-group-mapper.component.scss'],
  providers: [ListService, { provide: NgbDateAdapter, useClass: NgbDateNativeAdapter }]
})
export class ClassGroupMapperComponent implements OnInit {
  groupIds: string[];
  // classGroups: PagedResultDto<ClassGroupDto> = { items: [], totalCount: 0 };
  classGroups: ClassGroupInputDto[];
  

  selectedClassGroup: ClassGroupDto = {} as ClassGroupDto;

  form: FormGroup;

  isModalOpen = false;

  constructor(
    public readonly list: ListService,
    private classService: ClassService,
    private fb: FormBuilder,
  ) {}  

  ngOnInit() {
    this.classService.getClassGroupLit().subscribe((classGroup) => {
      this.selectedClassGroup = classGroup;
    });

    this.classService.getRegisteredClassGroupLit().subscribe(response => {
      this.classGroups = response;
      console.log(response)

    });
  }

  getGroupIdsByClassId(classId: string){
    this.classService.getGroupIdsByClassId(classId).subscribe((groupIds) => {
      this.groupIds = groupIds;
    });
  }

  updateClassGroups(classId: string, selectedGroupIds: string[]){
    this.classService.updateClassGroups(classId, selectedGroupIds).subscribe(res => {
      console.log(res)
    });
  }
}
