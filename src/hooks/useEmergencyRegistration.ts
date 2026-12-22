import { useState, useCallback, useEffect, useRef } from 'react';
import { EmergencyPatient, EmergencyRegistrationApi } from '../api/emergencyRegistrationApi';
import axios from 'axios';

interface EmergencyRegistrationHook {
  patient: EmergencyPatient | null;
  loading: boolean;
  error: string | null;
  registerPatient: (patientData: EmergencyPatient) => Promise<void>;
  updatePatient: (patientId: string, patientData: Partial<EmergencyPatient>) => Promise<void>;
  clearError: () => void;
}

export function useEmergencyRegistration(): EmergencyRegistrationHook {
  const [patient, setPatient] = useState<EmergencyPatient | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const cancelTokenRef = useRef<axios.CancelTokenSource | null>(null);

  const clearError = useCallback(() => {
    setError(null);
  }, []);

  const registerPatient = useCallback(async (patientData: EmergencyPatient) => {
    if (cancelTokenRef.current) {
      cancelTokenRef.current.cancel('Operation canceled due to new request.');
    }
    const cancelToken = axios.CancelToken.source();
    cancelTokenRef.current = cancelToken;

    setLoading(true);
    setError(null);

    try {
      const registeredPatient = await EmergencyRegistrationApi.registerEmergencyPatient(patientData, cancelToken);
      setPatient(registeredPatient);
    } catch (err: any) {
      if (axios.isCancel(err)) return;
      if (err.isCanceled) return;
      setError(err.message || 'Failed to register emergency patient.');
    } finally {
      setLoading(false);
      cancelTokenRef.current = null;
    }
  }, []);

  const updatePatient = useCallback(async (patientId: string, patientData: Partial<EmergencyPatient>) => {
    if (cancelTokenRef.current) {
      cancelTokenRef.current.cancel('Operation canceled due to new request.');
    }
    const cancelToken = axios.CancelToken.source();
    cancelTokenRef.current = cancelToken;

    setLoading(true);
    setError(null);

    try {
      const updatedPatient = await EmergencyRegistrationApi.updateEmergencyPatient(patientId, patientData, cancelToken);
      setPatient(updatedPatient);
    } catch (err: any) {
      if (axios.isCancel(err)) return;
      if (err.isCanceled) return;
      setError(err.message || 'Failed to update emergency patient.');
    } finally {
      setLoading(false);
      cancelTokenRef.current = null;
    }
  }, []);

  useEffect(() => {
    return () => {
      if (cancelTokenRef.current) {
        cancelTokenRef.current.cancel('Component unmounted, cancel in-flight requests');
      }
    };
  }, []);

  return { patient, loading, error, registerPatient, updatePatient, clearError };
}
