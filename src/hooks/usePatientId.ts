import { useState, useEffect, useCallback, useRef } from 'react';
import { assignPatientId, PatientIdResponse } from '../api/patientIdApi';
import axios, { CancelTokenSource } from 'axios';

interface UsePatientIdReturn {
  patientId: string | null;
  loading: boolean;
  error: string | null;
  assignId: (patientData: object) => void;
}

export const usePatientId = (): UsePatientIdReturn => {
  const [patientId, setPatientId] = useState<string | null>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const cancelTokenRef = useRef<CancelTokenSource | null>(null);

  const assignId = useCallback((patientData: object) => {
    // Cancel previous request if any
    if (cancelTokenRef.current) {
      cancelTokenRef.current.cancel('Operation canceled due to new request.');
    }

    const source = axios.CancelToken.source();
    cancelTokenRef.current = source;

    setLoading(true);
    setError(null);
    setPatientId(null);

    assignPatientId(patientData, source)
      .then((res: PatientIdResponse) => {
        setPatientId(res.patientId);
        setLoading(false);
      })
      .catch((err: Error) => {
        if (axios.isCancel(err)) {
          // Request cancelled, do nothing
        } else {
          setError(err.message);
        }
        setLoading(false);
      });
  }, []);

  useEffect(() => {
    return () => {
      if (cancelTokenRef.current) {
        cancelTokenRef.current.cancel('Component unmounted');
        cancelTokenRef.current = null;
      }
    };
  }, []);

  return { patientId, loading, error, assignId };
};
