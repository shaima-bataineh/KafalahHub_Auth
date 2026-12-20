/** Response of GET /user/me. */
export interface UserProfile {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  role: string;
  createdAt: string;
}