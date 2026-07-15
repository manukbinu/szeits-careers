export interface StaffAccount {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  isActive: boolean;
  isEmailVerified: boolean;
  createdAt: string;
}

export interface CreateStaffAccountRequest {
  email: string;
  firstName: string;
  lastName: string;
  role: string;
}
