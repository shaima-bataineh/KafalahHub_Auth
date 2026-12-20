export type UserRole = 'Admin' | 'CaseOfficer' | 'Sponsor';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RefreshRequest {
  refreshToken: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  role: UserRole;
  refreshToken: string;
}

export interface Session extends LoginResponse {
  email: string;
}