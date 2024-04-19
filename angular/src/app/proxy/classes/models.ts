import type { EntityDto } from '@abp/ng.core';
import type { GroupDto } from '../groups/models';

export interface ClassDto extends EntityDto<string> {
  name?: string;
}

export interface ClassGroupDto extends EntityDto<string> {
  classes: ClassDto[];
  groups: GroupDto[];
}

export interface ClassGroupInputDto extends EntityDto<string> {
  classId?: string;
  groupId?: string;
  className?: string;
  groupName?: string;
}

export interface CreateUpdateClassDto {
  name: string;
}
