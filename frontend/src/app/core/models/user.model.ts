export interface User {
  username: string;
  fullName: string;
  token: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  fullName: string;
  username: string;
}
