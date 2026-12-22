import { useState, useEffect, useCallback, useRef } from 'react';
import axios from 'axios';
import { Diagnosis, DiagnosisCreatePayload, fetchDiagnoses, createDiagnosis, updateDiagnosis, APIError, DiagnosisStatus } from '../api/diagnosesApi';

interface UseDiagnosisReturn {
  diagnoses: Diagnosis[];
  loading: boolean;
  error: string | null;
  fetchList: (clinicalRecordId: string) => void;
  addDiagnosis: (payload: DiagnosisCreatePayload) => Promise<boolean>;
  updateDiagnosisStatus: (id: string, status: DiagnosisStatus) => Promise<boolean>;
}

export const useDiagnosis = (clinicalRecordId: string): UseDiagnosisReturn => {
  const [diagnoses, setDiagnoses] = useState<Diagnosis[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const cancelSource = useRef<axios.CancelTokenSource | null>(null);

  const fetchList = useCallback(
    async (recordId: string) => {
      setLoading(true);
      setError(null);

      cancelSource.current?.cancel('Operation canceled due to new request.');
      cancelSource.current = axios.CancelToken.source();

      try {
        const data = await fetchDiagnoses(recordId, cancelSource.current.token);
        setDiagnoses(data);
      } catch (apiError) {
        if (axios.isCancel(apiError)) {
          // fetch aborted, do nothing
          return;
        }
        if (apiError instanceof APIError) {
          setError(apiError.message);
        } else {
          setError('Failed to fetch diagnoses');
        }
      } finally {
        setLoading(false);
      }
    },
    []
  );

  const addDiagnosis = useCallback(
    async (payload: DiagnosisCreatePayload): Promise<boolean> => {
      setError(null);
      try {
        const data = await createDiagnosis(payload, cancelSource.current ? cancelSource.current.token : undefined);
        setDiagnoses((prev) => [...prev, data]);
        return true;
      } catch (apiError) {
        if (axios.isCancel(apiError)) {
          return false;
        }
        if (apiError instanceof APIError) {
          setError(apiError.message);
        } else {
          setError('Failed to add diagnosis');
        }
        return false;
      }
    },
    []
  );

  const updateDiagnosisStatus = useCallback(
    async (id: string, status: DiagnosisStatus): Promise<boolean> => {
      setError(null);
      try {
        const updated = await updateDiagnosis(id, { status }, cancelSource.current ? cancelSource.current.token : undefined);
        setDiagnoses((prev) => prev.map((d) => (d.id === id ? updated : d)));
        return true;
      } catch (apiError) {
        if (axios.isCancel(apiError)) {
          return false;
        }
        if (apiError instanceof APIError) {
          setError(apiError.message);
        } else {
          setError('Failed to update diagnosis status');
        }
        return false;
      }
    },
    []
  );

  useEffect(() => {
    fetchList(clinicalRecordId);
    return () => {
      cancelSource.current?.cancel('Component unmounted, cancel fetch.');
    };
  }, [clinicalRecordId, fetchList]);

  return {
    diagnoses,
    loading,
    error,
    fetchList,
    addDiagnosis,
    updateDiagnosisStatus,
  };
};
