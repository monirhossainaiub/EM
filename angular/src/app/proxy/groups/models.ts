import type { EntityDto } from '@abp/ng.core';

export interface CreateUpdateGroupDto {
  name: string;
}

export interface GroupDto extends EntityDto<string> {
  name?: string;
}
