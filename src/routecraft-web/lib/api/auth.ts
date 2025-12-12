import { apiClient } from './client';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string; // Backend returns "Token" but JSON serialization converts to "token"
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
    console.log('Login response:', response); // Debug
    if (response && response.token) {
      console.log('Setting token:', response.token.substring(0, 20) + '...'); // Debug
      
      // Save token directly to localStorage first
      if (typeof window !== 'undefined') {
        try {
          localStorage.setItem('auth_token', response.token);
          console.log('Token saved directly to localStorage'); // Debug
          
          // Verify immediately
          const verifyToken = localStorage.getItem('auth_token');
          console.log('Token verification:', {
            exists: !!verifyToken,
            length: verifyToken?.length || 0,
            matches: verifyToken === response.token,
            allKeys: Object.keys(localStorage),
          }); // Debug
          
          if (!verifyToken || verifyToken !== response.token) {
            console.error('CRITICAL: Token was not saved correctly!');
            console.error('Expected:', response.token.substring(0, 20));
            console.error('Got:', verifyToken?.substring(0, 20) || 'null');
          }
        } catch (error) {
          console.error('Error saving token to localStorage:', error);
        }
      }
      
      // Also call setToken for consistency
      apiClient.setToken(response.token);
    } else {
      console.error('No token in response:', response); // Debug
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



