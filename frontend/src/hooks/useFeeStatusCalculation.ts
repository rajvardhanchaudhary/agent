import { useState, useEffect, useCallback, useMemo } from 'react';
import { fetchPatientFeeStatus, PatientFeeStatus, ApiError } from '../api/feeStatusApi';
import axios from 'axios';

interface UseFeeStatusCalculationParams {
  patientId: string;
}

interface UseFeeStatusCalculationReturn {
  feeStatus: PatientFeeStatus | null;
  isLoading: boolean;
  error: string | null;
  refresh: () => void;
}

export function useFeeStatusCalculation({ patientId }: UseFeeStatusCalculationParams): UseFeeStatusCalculationReturn {
  const [feeStatus, setFeeStatus] = useState<PatientFeeStatus | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const fetchData = useCallback(() => {
    const controller = axios.CancelToken.source();

    async function loadData() {
      setIsLoading(true);
      setError(null);

      try {
        const result = await fetchPatientFeeStatus({ patientId, cancelToken: controller });
        setFeeStatus(result);
        setIsLoading(false);
      } catch (err) {
        setFeeStatus(null);
        if (err instanceof ApiError) {
          if (err.status === 401) {
            setError('Authentication required. Please login.');
          } else if (err.status === 403) {
            setError('Access forbidden. You do not have permission.');
          } else if (err.status === 404) {
            setError('Fee status data not found for patient.');
          } else if (err.message === 'Request cancelled') {
            // Abort, don't set error
          } else {
            setError('Failed to fetch fee status. Please try again.');
          }
        } else {
          setError('An unexpected error occurred.');
        }
        setIsLoading(false);
      }
    }

    loadData();

    return () => {
      controller.cancel('Operation cancelled by useEffect cleanup');
    };
  }, [patientId]);

  // Initial load
  useEffect(() => {
    const cleanup = fetchData();
    return cleanup;
  }, [fetchData]);

  const refresh = useCallback(() => {
    fetchData();
  }, [fetchData]);

  return useMemo(() => ({ feeStatus, isLoading, error, refresh }), [feeStatus, isLoading, error, refresh]);
}
