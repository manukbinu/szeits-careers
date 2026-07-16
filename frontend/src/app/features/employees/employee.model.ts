import { EmploymentStatus, EmploymentType, WorkMode } from '../../core/models/enums';

export interface Employee {
  id: number;
  employeeCode: string;
  fullName: string;
  email: string;
  jobTitle: string;
  departmentId: number;
  departmentName: string;
  employmentType: EmploymentType;
  workMode: WorkMode;
  hireDate: string;
  employmentStatus: EmploymentStatus;
  managerId: number | null;
  managerName: string | null;
}

export interface EmployeeListItem {
  id: number;
  employeeCode: string;
  fullName: string;
  email: string;
  jobTitle: string;
  departmentName: string;
  employmentStatus: EmploymentStatus;
}

export interface DirectAddEmployeeRequest {
  email: string;
  firstName: string;
  lastName: string;
  departmentId: number;
  jobTitle: string;
  employmentType: EmploymentType;
  workMode: WorkMode;
  hireDate: string;
  managerId?: number | null;
}

export interface ConvertToEmployeeRequest {
  departmentId: number;
  jobTitle: string;
  employmentType: EmploymentType;
  workMode: WorkMode;
  hireDate: string;
  managerId?: number | null;
}
