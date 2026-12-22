import { useState, useEffect, useCallback, useMemo } from 'react';
import { fetchFeesStatus, FeesStatusResponse, ApiError } from '../api/feeApi';
import axios from 'axios';

interface UseFeeStatusResult {
  owesFees: boolean;
  exemptionCriteria: { id: string; description: string; isExempt: boolean }[];
  loading: boolean;
  error: string | null;
  reload: () => void;
}

export const useFeeStatus = (patientId: string | null): UseFeeStatusResult => {
  const [data, setData] = useState<FeesStatusResponse | null>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  // Memoize patientId to prevent stale closures
  const pid = useMemo(() => patientId, [patientId]);

  const load = useCallback(() => {
    if (!pid) {
      setData(null);
      setError(null);
      setLoading(false);
      return;
    }
    const source = axios.CancelToken.source();
    setLoading(true);
    setError(null);
    const fetchData = async () => {
      try {
        const res = await fetchFeesStatus(pid, source);
        setData(res);
        setLoading(false);
      } catch (err) {
        if (err instanceof ApiError) {
          if (err.status !== 499) { // Ignore cancellation
            setError(err.message);
            setLoading(false);
          }
        } else {
          setError('An unknown error occurred.');
          setLoading(false);
        }
      }
    };
    fetchData();
    return () => {
      source.cancel('Component unmounted or new request initiated');
    };
  }, [pid]);

  useEffect(() => {
    const cleanup = load();
    return () => {
      if (typeof cleanup === 'function') {
        cleanup();
      }
    };
  }, [load]);

  return {
    owesFees: data?.owesFees ?? false,
    exemptionCriteria: data?.exemptionCriteria ?? [],
    loading,
    error,
    reload: load,
  };
};
