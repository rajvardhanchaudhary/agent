import axios, { AxiosError, CancelTokenSource } from 'axios';

const BASE_URL = process.env.REACT_APP_API_BASE_URL || '';

export interface RegistrationData {
  firstName: string;
  lastName: string;
  dateOfBirth: string; // ISO string
  gender: 'male' | 'female' | 'other';
  contactNumber: string;
  email?: string;
  address?: string;
  registrationType: 'online' | 'walkin';
}

export interface RegistrationResponse {
  patientId: string;
  message: string;
}

export interface APIError {
  status: number;
  message: string;
}

// Sanitize inputs by trimming all string fields
function sanitizeData(data: RegistrationData): RegistrationData {
  return {
    ...data,
    firstName: data.firstName.trim(),
    lastName: data.lastName.trim(),
    dateOfBirth: data.dateOfBirth.trim(),
    gender: data.gender,
    contactNumber: data.contactNumber.trim(),
    email: data.email?.trim() || undefined,
    address: data.address?.trim() || undefined,
    registrationType: data.registrationType,
  };
}

export async function registerPatient(
  data: RegistrationData,
  cancelToken?: CancelTokenSource
): Promise<RegistrationResponse> {
  try {
    const sanitizedData = sanitizeData(data);
    const response = await axios.post<RegistrationResponse>(`${BASE_URL}/registrations`, sanitizedData, {
      cancelToken: cancelToken ? cancelToken.token : undefined,
    });
    return response.data;
  } catch (error) {
    if (axios.isCancel(error)) {
      throw new Error('Request cancelled');
    }
    if (error && typeof error === 'object' && (error as AxiosError).isAxiosError) {
      const axiosError = error as AxiosError;
      const status = axiosError.response?.status || 500;
      let message = 'An error occurred during registration.';
      if (status === 401) {
        message = 'Unauthorized access. Please login again.';
      } else if (status === 403) {
        message = 'Forbidden. You do not have permission to perform this action.';
      } else if (status === 404) {
        message = 'Resource not found. Please contact support.';
      }
      throw { status, message };
    }
    throw { status: 500, message: 'Unexpected error occurred.' };
  }
}
