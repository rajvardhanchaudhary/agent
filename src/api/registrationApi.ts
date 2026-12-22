import axios, { AxiosError, AxiosResponse, CancelTokenSource } from 'axios';

const BASE_URL = process.env.REACT_APP_API_BASE_URL || '';

function getAuthToken(): string | null {
  return localStorage.getItem('accessToken');  // Adapt based on auth storage
}

const axiosInstance = axios.create({
  baseURL: BASE_URL,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add interceptor to inject auth token
axiosInstance.interceptors.request.use(
  config => {
    const token = getAuthToken();
    if (token) {
      config.headers = config.headers || {};
      config.headers['Authorization'] = `Bearer ${token}`;
    }
    return config;
  },
  error => Promise.reject(error)
);

export interface PatientRegistrationData {
  firstName: string;
  lastName: string;
  dateOfBirth: string; // ISO string yyyy-mm-dd
  phoneNumber: string;
  email?: string;
  address?: string;
  [key: string]: any;
}

export interface ApiResponse<T> {
  data: T;
  message: string;
}

export interface ApiError {
  status: number;
  message: string;
}

export const registerPreRegistrationPatient = async (
  data: PatientRegistrationData,
  cancelToken?: CancelTokenSource
): Promise<ApiResponse<{}>> => {
  try {
    const response: AxiosResponse<ApiResponse<{}>> = await axiosInstance.post(
      '/pre-registration',
      data,
      { cancelToken: cancelToken?.token }
    );
    return response.data;
  } catch (error) {
    if (axios.isCancel(error)) {
      throw new Error('Request cancelled');
    }
    const err = error as AxiosError;
    if (err.response) {
      const status = err.response.status;
      if ([401, 403, 404].includes(status)) {
        throw new ApiErrorException(status, `API error: ${status}`);
      }
      throw new ApiErrorException(status, err.response.data?.message || 'An error occurred');
    }
    throw new Error('Network error or request timed out');
  }
};

export const registerWalkInPatient = async (
  data: PatientRegistrationData,
  cancelToken?: CancelTokenSource
): Promise<ApiResponse<{}>> => {
  try {
    const response: AxiosResponse<ApiResponse<{}>> = await axiosInstance.post(
      '/walk-in-registration',
      data,
      { cancelToken: cancelToken?.token }
    );
    return response.data;
  } catch (error) {
    if (axios.isCancel(error)) {
      throw new Error('Request cancelled');
    }
    const err = error as AxiosError;
    if (err.response) {
      const status = err.response.status;
      if ([401, 403, 404].includes(status)) {
        throw new ApiErrorException(status, `API error: ${status}`);
      }
      throw new ApiErrorException(status, err.response.data?.message || 'An error occurred');
    }
    throw new Error('Network error or request timed out');
  }
};

export class ApiErrorException extends Error {
  readonly status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}
