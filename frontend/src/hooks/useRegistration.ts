import { useState, useCallback, useEffect, useRef } from 'react';
import { RegistrationData, RegistrationResponse, APIError, registerPatient } from '../api/registrationApi';
import axios, { CancelTokenSource } from 'axios';

interface UseRegistrationResult {
  loading: boolean;
  error: string | null;
  successData: RegistrationResponse | null;
  register: (data: RegistrationData) => Promise<void>;
  reset: () => void;
}

export function useRegistration(): UseRegistrationResult {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successData, setSuccessData] = useState<RegistrationResponse | null>(null);

  const cancelTokenRef = useRef<CancelTokenSource | null>(null);

  const register = useCallback(async (data: RegistrationData) => {
    setLoading(true);
    setError(null);
    setSuccessData(null);

    if (cancelTokenRef.current) {
      cancelTokenRef.current.cancel('Cancelled due to new registration request');
    }
    cancelTokenRef.current = axios.CancelToken.source();

    try {
      const response = await registerPatient(data, cancelTokenRef.current);
      setSuccessData(response);
    } catch (err) {
      if (axios.isCancel(err)) {
        // Do nothing, request was cancelled
      } else if (typeof err === 'object' && err !== null && 'message' in err) {
        setError((err as APIError).message || 'Registration failed');
      } else {
        setError('Registration failed');
      }
    } finally {
      setLoading(false);
    }
  }, []);

  const reset = useCallback(() => {
    setError(null);
    setSuccessData(null);
    setLoading(false);
    if (cancelTokenRef.current) {
      cancelTokenRef.current.cancel('Reset called');
      cancelTokenRef.current = null;
    }
  }, []);

  useEffect(() => {
    return () => {
      if (cancelTokenRef.current) {
        cancelTokenRef.current.cancel('Component unmounted');
      }
    };
  }, []);

  return { loading, error, successData, register, reset };
}
