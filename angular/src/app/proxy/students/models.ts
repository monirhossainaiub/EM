import type { Gender } from '../enums/gender.enum';
import type { AuditedEntityDto } from '@abp/ng.core';

export interface CreateUpdateStudentDto {
  name: string;
  rollNumber: number;
  dateOfBirth?: string;
  contactNumber?: string;
  address?: string;
  email?: string;
  gender: Gender;
  enrollmentDate?: string;
  grade?: number;
}

export interface StudentDto extends AuditedEntityDto<string> {
  name?: string;
  rollNumber: number;
  dateOfBirth?: string;
  contactNumber?: string;
  address?: string;
  email?: string;
  gender: Gender;
  enrollmentDate?: string;
  grade: number;
}
