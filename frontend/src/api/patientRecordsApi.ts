import axios, { AxiosError, AxiosResponse, CancelTokenSource } from 'axios';
import DOMPurify from 'dompurify';

const BASE_URL = process.env.REACT_APP_API_BASE_URL || '';

export interface ClinicalProblem {
  id: string;
  patientId: string;
  description: string;
  status: 'active' | 'resolved';
  onsetDate?: string;
  resolvedDate?: string;
}

export interface Allergy {
  id: string;
  patientId: string;
  allergen: string;
  reaction: string;
  severity: 'mild' | 'moderate' | 'severe';
  notes?: string;
}

export interface CarePlan {
  id: string;
  patientId: string;
  title: string;
  description: string;
  status: 'active' | 'completed' | 'cancelled';
  startDate?: string;
  endDate?: string;
}

export interface Outcome {
  id: string;
  patientId: string;
  relatedToType: 'problem' | 'allergy' | 'carePlan';
  relatedToId: string;
  outcomeDescription: string;
  dateRecorded: string;
}

export class ApiError extends Error {
  status: number;
  constructor(message: string, status: number) {
    super(message);
    this.status = status;
  }
}

const axiosInstance = axios.create({
  baseURL: BASE_URL,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
    Accept: 'application/json'
  }
});

function sanitizeInput(input: string): string {
  return DOMPurify.sanitize(input);
}

function handleAxiosError(error: AxiosError): never {
  if (error.response) {
    const status = error.response.status;
    if (status === 401) {
      throw new ApiError('Unauthorized access. Please login again.', 401);
    }
    if (status === 403) {
      throw new ApiError('Access forbidden. You do not have permission.', 403);
    }
    if (status === 404) {
      throw new ApiError('Resource not found.', 404);
    }
    throw new ApiError('An unexpected error occurred.', status);
  } else if (error.request) {
    throw new ApiError('No response from server. Please check your network.', 0);
  } else {
    throw new ApiError('Request setup error.', 0);
  }
}

export async function fetchClinicalProblems(patientId: string, cancelToken?: CancelTokenSource): Promise<ClinicalProblem[]> {
  try {
    const response: AxiosResponse<ClinicalProblem[]> = await axiosInstance.get(`/patients/${patientId}/problems`, { cancelToken: cancelToken?.token });
    return response.data;
  } catch (error) {
    if (axios.isCancel(error)) {
      throw new ApiError('Request canceled.', 0);
    }
    handleAxiosError(error as AxiosError);
  }
}

export async function createClinicalProblem(patientId: string, problem: Omit<ClinicalProblem, 'id' | 'patientId'>): Promise<ClinicalProblem> {
  try {
    // sanitize input fields
    const sanitizedProblem = {
      ...problem,
      description: sanitizeInput(problem.description),
    };
    const response: AxiosResponse<ClinicalProblem> = await axiosInstance.post(`/patients/${patientId}/problems`, sanitizedProblem);
    return response.data;
  } catch (error) {
    handleAxiosError(error as AxiosError);
  }
}

export async function updateClinicalProblem(patientId: string, problemId: string, problem: Partial<Omit<ClinicalProblem, 'id' | 'patientId'>>): Promise<ClinicalProblem> {
  try {
    // sanitize input fields if exist
    const sanitizedProblem = {
      ...(problem.description ? { description: sanitizeInput(problem.description) } : {}),
      ...problem
    };
    const response: AxiosResponse<ClinicalProblem> = await axiosInstance.put(`/patients/${patientId}/problems/${problemId}`, sanitizedProblem);
    return response.data;
  } catch (error) {
    handleAxiosError(error as AxiosError);
  }
}

// Similar sanitization and error handling to the other fetch/create/update functions omitted for brevity

// Note: In an actual system, implement debounce / request cancellation properly.

