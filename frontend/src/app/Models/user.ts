/** Response of GET /user/me. */
import { UserRole } from './auth';
export interface UserProfile {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  role: string;
  createdAt: string;
}

export interface UpdateProfileRequest {
  fullName?: string;
  phoneNumber?: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface UserListItem {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  role: UserRole;
  isActive: boolean;
  createdAt: string;
}

export interface UserQuery {
  search?: string;
  roleId?: number;
  isActive?: boolean;
  page: number;
  pageSize: number;
}

export type StaffRole = 'CaseOfficer' | 'Admin';

export interface CreateUserRequest {
  fullName: string;
  email: string;
  phoneNumber: string;
  password: string;
  role: StaffRole;
}

export interface RoleOption {
  id: number;
  name: UserRole;
}