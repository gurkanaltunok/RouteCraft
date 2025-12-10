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

export interface VerifyEmailRequest {
  email: string;
  verificationCode: string;
}

export interface VerifyEmailResponse {
  success: boolean;
  message: string;
  errors: string[];
}

export interface ResendVerificationCodeRequest {
  email: string;
}

export interface ResendVerificationCodeResponse {
  success: boolean;
  message: string;
  errors: string[];
}

export interface UserEmailStatusResponse {
  email: string;
  emailVerified: boolean;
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

  verifyEmail: async (request: VerifyEmailRequest): Promise<VerifyEmailResponse> => {
    return apiClient.post<VerifyEmailResponse>('/api/auth/verify-email', request);
  },

  resendVerificationCode: async (request: ResendVerificationCodeRequest): Promise<ResendVerificationCodeResponse> => {
    return apiClient.post<ResendVerificationCodeResponse>('/api/auth/resend-verification-code', request);
  },

  getEmailStatus: async (): Promise<UserEmailStatusResponse> => {
    return apiClient.get<UserEmailStatusResponse>('/api/auth/email-status');
  },

  logout: (): void => {
    apiClient.removeToken();
  },
};


