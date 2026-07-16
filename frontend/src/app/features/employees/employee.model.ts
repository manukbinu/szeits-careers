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
  terminationDate: string | null;
  employmentStatus: EmploymentStatus;
  managerId: number | null;
  managerName: string | null;
  countryId: number | null;
  timeZoneId: number | null;
  workEmail: string | null;
  baseSalary: number | null;
  salaryCurrency: string | null;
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

export interface UpdateEmployeeRequest {
  jobTitle: string;
  departmentId: number;
  managerId?: number | null;
  employmentType: EmploymentType;
  workMode: WorkMode;
  employmentStatus: EmploymentStatus;
  countryId?: number | null;
  timeZoneId?: number | null;
  workEmail?: string | null;
  baseSalary?: number | null;
  salaryCurrency?: string | null;
}

export interface TerminateEmployeeRequest {
  terminationDate: string;
  reason?: string | null;
}
