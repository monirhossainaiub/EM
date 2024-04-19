import type { ClassDto, ClassGroupDto, ClassGroupInputDto, CreateUpdateClassDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ClassService {
  apiName = 'Default';
  

  create = (input: CreateUpdateClassDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ClassDto>({
      method: 'POST',
      url: '/api/app/class',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/class/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ClassDto>({
      method: 'GET',
      url: `/api/app/class/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getClassGroupLit = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, ClassGroupDto>({
      method: 'GET',
      url: '/api/app/class/class-group-lit',
    },
    { apiName: this.apiName,...config });
  

  getGroupIdsByClassId = (classId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, string[]>({
      method: 'GET',
      url: `/api/app/class/group-ids-by-class-id/${classId}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<ClassDto>>({
      method: 'GET',
      url: '/api/app/class',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getRegisteredClassGroupLit = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, ClassGroupInputDto[]>({
      method: 'GET',
      url: '/api/app/class/registered-class-group-lit',
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: CreateUpdateClassDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ClassDto>({
      method: 'PUT',
      url: `/api/app/class/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });
  

  updateClassGroups = (classId: string, selectedGroupIds: string[], config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'PUT',
      url: `/api/app/class/class-groups/${classId}`,
      body: selectedGroupIds,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
