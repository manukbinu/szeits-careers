export interface CurrentUser {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  profilePictureUrl: string | null;
  roles: string[];
  permissions: string[];
}
