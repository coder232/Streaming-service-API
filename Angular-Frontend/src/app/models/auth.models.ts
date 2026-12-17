export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  subscriptionId: number;
}

export interface AuthResponse {
  token: string;
  username: string;
  role: string;
}

export interface RegisterResponse {
  username: string;
  email: string;
  role: string;
}

export interface CurrentUser {
  username: string;
  role: string;
  token: string;
}
