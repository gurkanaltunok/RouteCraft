const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5007';

class ApiClient {
  private baseUrl: string;

  constructor(baseUrl: string) {
    this.baseUrl = baseUrl;
  }

  private async request<T>(
    endpoint: string,
    options: RequestInit = {}
  ): Promise<T> {
    const token = this.getToken();
    console.log('API Request:', endpoint, 'Token exists?', !!token); // Debug
    
    // Get token FIRST and ensure it's available
    const currentToken = token;
    if (!currentToken) {
      console.warn('No token available for request:', endpoint); // Debug
    }
    
    // Build headers object - START FRESH, don't merge with options.headers
    const headers: Record<string, string> = {};
    
    // Set Content-Type
    headers['Content-Type'] = 'application/json';
    
    // Add Authorization header if token exists
    if (currentToken) {
      headers['Authorization'] = `Bearer ${currentToken}`;
      console.log('Authorization header added:', `Bearer ${currentToken.substring(0, 20)}...`); // Debug
    }
    
    // Build request options - DO NOT spread options, build from scratch
    const requestOptions: RequestInit = {
      method: options.method || 'GET',
      headers: headers, // Set headers directly
      credentials: 'include',
    };
    
    // Add body if present
    if (options.body) {
      requestOptions.body = options.body;
    }
    
    // Log what we're sending
    console.log('=== FETCH REQUEST DEBUG ===');
    console.log('URL:', `${this.baseUrl}${endpoint}`);
    console.log('Method:', requestOptions.method);
    console.log('Headers object:', headers);
    console.log('Headers keys:', Object.keys(headers));
    console.log('Authorization in headers?', 'Authorization' in headers);
    console.log('Authorization value:', headers['Authorization']?.substring(0, 50) + '...');
    console.log('Request options headers:', requestOptions.headers);
    console.log('==========================');
    
    let response: Response;
    try {
      // Use fetch directly with plain object - Request object sometimes doesn't serialize headers correctly
      const url = `${this.baseUrl}${endpoint}`;
      const fetchOptions: RequestInit = {
        method: requestOptions.method,
        headers: headers, // Plain object - browser will serialize correctly
        credentials: 'include',
      };
      
      if (requestOptions.body) {
        fetchOptions.body = requestOptions.body;
      }
      
      // Final verification before fetch
      console.log('About to fetch with headers:', JSON.stringify(headers, null, 2));
      
      response = await fetch(url, fetchOptions);
    } catch (error: any) {
      // Network error (backend not running, CORS issue, etc.)
      throw new Error(`Failed to connect to server. Please make sure the backend is running. ${error.message || ''}`);
    }

    if (!response.ok) {
      // 401 Unauthorized - token might be invalid or expired
      if (response.status === 401) {
        // Don't remove token immediately - might be a backend issue
        // Only remove if we're sure token is invalid
        console.warn('401 Unauthorized received. Token was:', this.getToken() ? 'present' : 'missing'); // Debug
        // Only remove token if it exists (to avoid removing valid tokens due to backend issues)
        const currentToken = this.getToken();
        if (currentToken) {
          console.warn('Removing token due to 401 error'); // Debug
          this.removeToken();
        }
        const error = new Error('Unauthorized');
        (error as any).status = 401;
        throw error;
      }
      
      // 404 is a normal case for some endpoints (e.g., user hasn't rated yet)
      if (response.status === 404) {
        const error = new Error('Not Found');
        (error as any).status = 404;
        throw error;
      }
      
      let errorMessage = `HTTP error! status: ${response.status}`;
      try {
        const errorData = await response.json();
        // Handle RegisterResponse with errors array
        if (errorData.errors && Array.isArray(errorData.errors)) {
          errorMessage = errorData.errors.join(', ');
        } else if (errorData.message) {
          errorMessage = errorData.message;
        }
      } catch {
        // If response is not JSON, use status text
        errorMessage = response.statusText || errorMessage;
      }
      const error = new Error(errorMessage);
      (error as any).status = response.status;
      throw error;
    }

    return response.json();
  }

  private getToken(): string | null {
    if (typeof window === 'undefined') {
      console.warn('getToken: window is undefined'); // Debug
      return null;
    }
    
    try {
      const token = localStorage.getItem('auth_token');
      // Only log if token is missing (to reduce console noise)
      if (!token) {
        console.warn('getToken: No token found. localStorage keys:', Object.keys(localStorage)); // Debug
      }
      return token;
    } catch (error) {
      console.error('Error reading token from localStorage:', error); // Debug
      return null;
    }
  }

  setToken(token: string): void {
    if (typeof window !== 'undefined') {
      try {
        localStorage.setItem('auth_token', token);
        console.log('Token saved to localStorage'); // Debug
        // Verify it was saved
        const saved = localStorage.getItem('auth_token');
        if (!saved) {
          console.error('Token was not saved to localStorage!');
        }
      } catch (error) {
        console.error('Error saving token to localStorage:', error);
      }
    } else {
      console.warn('window is undefined, cannot save token');
    }
  }

  removeToken(): void {
    if (typeof window !== 'undefined') {
      localStorage.removeItem('auth_token');
    }
  }

  async get<T>(endpoint: string): Promise<T> {
    return this.request<T>(endpoint, { method: 'GET' });
  }

  async post<T>(endpoint: string, data?: any): Promise<T> {
    return this.request<T>(endpoint, {
      method: 'POST',
      body: data ? JSON.stringify(data) : undefined,
    });
  }

  async put<T>(endpoint: string, data?: any): Promise<T> {
    return this.request<T>(endpoint, {
      method: 'PUT',
      body: data ? JSON.stringify(data) : undefined,
    });
  }

  async delete<T>(endpoint: string): Promise<T> {
    return this.request<T>(endpoint, { method: 'DELETE' });
  }
}

export const apiClient = new ApiClient(API_BASE_URL);

