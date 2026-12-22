import axios, { AxiosError, AxiosResponse, CancelTokenSource } from 'axios';

const baseURL = process.env.REACT_APP_API_BASE_URL || '';

export interface RegistrationData {
  firstName: string;
  lastName: string;
  dateOfBirth: string; // ISO string yyyy-mm-dd
  gender: 'male' | 'female' | 'other';
  contactNumber: string;
  email?: string;
  address?: string;
  registrationMode: 'online' | 'walkin';
}

export interface RegistrationResponse {
  registrationId: string;
  status: 'pending' | 'completed' | 'failed';
  message: string;
}

export interface ApiError {
  status: number;
  message: string;
}

// Helper function to get token from localStorage or other secure storage
function getAuthToken(): string | null {
  // Implement your auth token retrieval logic here (e.g., JWT from localStorage)
  return localStorage.getItem('authToken');
}

// Function to refresh token
async function refreshAuthToken(): Promise<string | null> {
  // Implement your token refresh logic here
  // For example, call refresh endpoint and update localStorage
  // Return new token if successful, null otherwise
  try {
    const response = await axios.post(`${baseURL}/api/auth/refresh-token`, {}, { withCredentials: true });
    if (response.status === 200 && response.data?.token) {
      const newToken = response.data.token;
      localStorage.setItem('authToken', newToken);
      return newToken;
    }
    return null;
  } catch {
    return null;
  }
}

const apiClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json'
  },
  timeout: 10000
});

// Add a request interceptor to add authorization header
apiClient.interceptors.request.use(
  (config) => {
    const token = getAuthToken();
    if (token && config.headers) {
      config.headers['Authorization'] = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Response interceptor to handle token expiry and retry
apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;

    if (error.response && error.response.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;
      const newToken = await refreshAuthToken();
      if (newToken) {
        originalRequest.headers['Authorization'] = `Bearer ${newToken}`;
        return apiClient(originalRequest);
      }
      return Promise.reject(new Error('Unauthorized access. Please login again.'));
    }
    return Promise.reject(error);
  }
);

export const registerPatient = async (
  data: RegistrationData,
  cancelToken?: CancelTokenSource
): Promise<RegistrationResponse> => {
  try {
    // Transform frontend data model to backend expected model
    const patientName = `${data.firstName.trim()} ${data.lastName.trim()}`;

    // Compose post URL based on registration mode
    const url = data.registrationMode === 'online' ? '/api/registrations/online' : '/api/registrations/walkin';

    const postData = {
      patientName,
      dateOfBirth: data.dateOfBirth,
      gender: data.gender,
      contactNumber: data.contactNumber.trim(),
      email: data.email?.trim() || null,
      address: data.address?.trim() || null
    };

    const response: AxiosResponse<RegistrationResponse> = await apiClient.post<RegistrationResponse>(
      url,
      postData,
      { cancelToken: cancelToken?.token }
    );
    return response.data;
  } catch (error) {
    if (axios.isCancel(error)) {
      throw new Error('Request cancelled');
    }
    if (error && (error as AxiosError).response) {
      const axiosError = error as AxiosError;
      const status = axiosError.response?.status || 500;
      if (status === 401) {
        throw new Error('Unauthorized access. Please login again.');
      } else if (status === 403) {
        throw new Error('You do not have permission to perform this action.');
      } else if (status === 404) {
        throw new Error('Registration service not found.');
      } else {
        throw new Error('Failed to register patient. Please try again later.');
      }
    }
    throw new Error('Network error. Please check your connection.');
  }
};
