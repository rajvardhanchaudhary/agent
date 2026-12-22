import { useState, useCallback, useEffect, useRef } from 'react';
import { patientApi, PatientDemographics, PatientIdResponse } from '../api/patientApi';

export interface DemographicsState {
  demographics: PatientDemographics;
  patientId: string | null;
  loading: boolean;
  error: string | null;
}

export function usePatientDemographics(initialFacilityId: string) {
  const [demographics, setDemographics] = useState<PatientDemographics>({
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    gender: 'male',
    address: '',
    phoneNumber: '',
    email: '',
    facilityId: initialFacilityId
  });

  const [patientId, setPatientId] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Using ref to store the mounted status for safe setState
  const isMounted = useRef(true);

  const currentCallId = useRef(0);

  useEffect(() => {
    isMounted.current = true;
    return () => {
      isMounted.current = false;
    };
  }, []);

  const setField = useCallback(<K extends keyof PatientDemographics>(key: K, value: PatientDemographics[K]) => {
    setDemographics(prev => ({ ...prev, [key]: value }));
  }, []);

  // Submit registration and get patient id
  const registerPatient = useCallback(async () => {
    const callId = ++currentCallId.current;
    if (isMounted.current) {
      setLoading(true);
      setError(null);
      setPatientId(null);
    }
    try {
      const response: PatientIdResponse = await patientApi.registerPatient(demographics);
      if (isMounted.current && callId === currentCallId.current) {
        setPatientId(response.patientId);
      }
    } catch (err: unknown) {
      if (isMounted.current && callId === currentCallId.current) {
        if (err instanceof Error) {
          if (err.message !== 'Request cancelled') {
            setError(err.message);
          }
        } else {
          setError('Unknown error occurred');
        }
      }
    } finally {
      if (isMounted.current && callId === currentCallId.current) {
        setLoading(false);
      }
    }
  }, [demographics]);

  return {
    demographics,
    patientId,
    loading,
    error,
    setField,
    registerPatient
  };
}
