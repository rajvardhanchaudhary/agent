import { useState, useEffect, useCallback, useRef } from 'react';
import { DemographicsData, PatientIDResponse, sendDemographics } from '../api/patientApi';
import axios from 'axios';

export interface UseCaptureDemographicsResult {
  demographics: DemographicsData;
  patientId: string | null;
  loading: boolean;
  error: string | null;
  updateField: (field: keyof DemographicsData, value: string) => void;
  submitDemographics: () => Promise<void>;
  reset: () => void;
}

const initialDemographics: DemographicsData = {
  firstName: '',
  lastName: '',
  dateOfBirth: '',
  gender: 'male',
  address: '',
  phoneNumber: '',
};

export const useCaptureDemographics = (): UseCaptureDemographicsResult => {
  const [demographics, setDemographics] = useState<DemographicsData>(initialDemographics);
  const [patientId, setPatientId] = useState<string | null>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const cancelSourceRef = useRef<axios.CancelTokenSource | null>(null);

  const updateField = useCallback((field: keyof DemographicsData, value: string) => {
    setDemographics((prev) => ({ ...prev, [field]: value }));
  }, []);

  const submitDemographics = useCallback(async () => {
    setLoading(true);
    setError(null);
    setPatientId(null);

    if (cancelSourceRef.current) {
      cancelSourceRef.current.cancel('Request cancelled due to new submission');
    }
    cancelSourceRef.current = axios.CancelToken.source();

    try {
      // Sanitize inputs by trimming strings
      const sanitizedData: DemographicsData = {
        ...demographics,
        firstName: demographics.firstName.trim(),
        lastName: demographics.lastName.trim(),
        dateOfBirth: demographics.dateOfBirth.trim(),
        gender: demographics.gender,
        address: demographics.address?.trim() || '',
        phoneNumber: demographics.phoneNumber.trim(),
      };

      const res: PatientIDResponse = await sendDemographics(sanitizedData, cancelSourceRef.current);
      setPatientId(res.patientId);
    } catch (err: any) {
      if (err.message === 'Request cancelled') {
        // ignore cancelled error
        return;
      }
      setError(err.message ?? 'Failed to submit demographics.');
    } finally {
      setLoading(false);
    }
  }, [demographics]);

  useEffect(() => {
    return () => {
      if (cancelSourceRef.current) {
        cancelSourceRef.current.cancel('Component unmounted');
      }
    };
  }, []);

  const reset = useCallback(() => {
    setDemographics(initialDemographics);
    setPatientId(null);
    setError(null);
    setLoading(false);
    if (cancelSourceRef.current) {
      cancelSourceRef.current.cancel('Reset called');
      cancelSourceRef.current = null;
    }
  }, []);

  return {
    demographics,
    patientId,
    loading,
    error,
    updateField,
    submitDemographics,
    reset,
  };
};
