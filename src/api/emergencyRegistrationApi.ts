import axios, { AxiosError, AxiosRequestConfig, CancelTokenSource } from 'axios';

const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || '';

function getAuthToken(): string | null {
  return localStorage.getItem('accessToken'); // Adjust as per auth logic
}

export interface EmergencyPatient {
  id?: string;
  name: string;
  age?: number;
  gender?: 'male' | 'female' | 'other';
  admissionDate: string; // ISO string
  contactNumber?: string;
  minimalInfoProvided: boolean; // set true for minimal info post admission
}

export interface ApiResponse<T> {
  data: T;
}

class EmergencyRegistrationApiClass {
  private static _axiosInstance = axios.create({
    baseURL: API_BASE_URL,
    headers: {
      'Content-Type': 'application/json'
    },
    timeout: 10000,
  });

  private static configureInterceptors() {
    this._axiosInstance.interceptors.request.use(config => {
      const token = getAuthToken();
      if (token) {
        config.headers = config.headers || {};
        config.headers['Authorization'] = `Bearer ${token}`;
      }
      return config;
    });

    this._axiosInstance.interceptors.response.use(
      response => response,
      error => {
        if (!error.response) {
          // Network or timeout error
          return Promise.reject({ message: 'Network error or server is unreachable.' });
        }

        const { status } = error.response;

        if ([401, 403].includes(status)) {
          return Promise.reject({ message: 'Unauthorized access. Please login again.', status });
        }
        if (status === 404) {
          return Promise.reject({ message: 'Requested resource not found.', status });
        }

        return Promise.reject({ message: 'An unexpected error occurred.', status });
      }
    );
  }

  static get axiosInstance() {
    if (!this._axiosInstance.interceptors.request.handlers.length) {
      this.configureInterceptors();
    }
    return this._axiosInstance;
  }

  static async registerEmergencyPatient(
    patient: EmergencyPatient,
    cancelToken?: CancelTokenSource
  ): Promise<EmergencyPatient> {
    try {
      const config: AxiosRequestConfig = {};
      if (cancelToken) config.cancelToken = cancelToken.token;

      const response = await this.axiosInstance.post<ApiResponse<EmergencyPatient>>(
        '/emergency-patients',
        patient,
        config
      );

      return response.data.data;
    } catch (error) {
      if (axios.isCancel(error)) {
        throw { isCanceled: true };
      }
      const err = error as AxiosError;
      if (err.response) {
        throw err.response.data || { message: 'Server error' };
      }
      throw { message: 'Network or unknown error' };
    }
  }

  static async updateEmergencyPatient(
    patientId: string,
    patient: Partial<EmergencyPatient>,
    cancelToken?: CancelTokenSource
  ): Promise<EmergencyPatient> {
    try {
      const config: AxiosRequestConfig = {};
      if (cancelToken) config.cancelToken = cancelToken.token;

      const response = await this.axiosInstance.put<ApiResponse<EmergencyPatient>>(
        `/emergency-patients/${patientId}`,
        patient,
        config
      );

      return response.data.data;
    } catch (error) {
      if (axios.isCancel(error)) {
        throw { isCanceled: true };
      }
      const err = error as AxiosError;
      if (err.response) {
        throw err.response.data || { message: 'Server error' };
      }
      throw { message: 'Network or unknown error' };
    }
  }
}

export const EmergencyRegistrationApi = EmergencyRegistrationApiClass;
