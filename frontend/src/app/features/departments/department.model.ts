export interface Department {
  id: number;
  name: string;
  description: string | null;
  isActive: boolean;
}

export interface CreateDepartmentRequest {
  name: string;
  description: string | null;
}

export type UpdateDepartmentRequest = CreateDepartmentRequest;
