export interface Department {
  id: number;
  name: string;
  description: string | null;
  isActive: boolean;
  managerEmployeeId: number | null;
  managerEmployeeName: string | null;
}

export interface CreateDepartmentRequest {
  name: string;
  description: string | null;
  managerEmployeeId?: number | null;
}

export type UpdateDepartmentRequest = CreateDepartmentRequest;
