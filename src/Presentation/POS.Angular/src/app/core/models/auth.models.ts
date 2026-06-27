export interface AuthResult {
  userId: string;
  username: string;
  email: string;
  fullName: string;
  roles: string[];
  permissions: string[];
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  mustChangePassword: boolean;
}

export interface CurrentUser {
  userId: string;
  username: string;
  email: string;
  fullName: string;
  defaultWarehouseId?: string | null;
  roles: string[];
  permissions: string[];
}

export interface LoginRequest {
  usernameOrEmail: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  fullName: string;
  password: string;
  phoneNumber?: string | null;
  defaultWarehouseId?: string | null;
  roles?: string[] | null;
}
