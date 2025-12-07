import { apiClient } from './client';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  email: string;
  userId: string;
  expiresAt: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  userName: string;
}

export interface RegisterResponse {
  userId: string;
  email: string;
  userName: string;
  success: boolean;
  errors: string[];
}

export const authApi = {
  login: async (request: LoginRequest): Promise<LoginResponse> => {
    const response = await apiClient.post<LoginResponse>('/api/auth/login', request);
    if (response.token) {
      apiClient.setToken(response.token);
    }
    return response;
  },

  register: async (request: RegisterRequest): Promise<RegisterResponse> => {
    return apiClient.post<RegisterResponse>('/api/auth/register', request);
  },

  logout: (): void => {
    apiClient.removeToken();
  },
};


