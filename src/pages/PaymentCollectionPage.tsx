import React, { useState, useCallback, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import axios from 'axios';
import { PaymentCollectionForm } from '../components/PaymentCollectionForm';

interface RouteParams {
  patientId: string;
}

interface PatientInfo {
  id: string;
  status: string;
  exemptions: string[];
  name: string;
}

const PATIENT_ID_REGEX = /^[a-f0-9\-]{36}$/i; // UUID v4 format validation

export const PaymentCollectionPage: React.FC = () => {
  const { patientId } = useParams<RouteParams>();
  const [patientInfo, setPatientInfo] = useState<PatientInfo | null>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const cancelSourceRef = React.useRef<axios.CancelTokenSource | null>(null);

  useEffect(() => {
    if (!patientId || !PATIENT_ID_REGEX.test(patientId)) {
      setError('Invalid patient identifier format.');
      return;
    }

    setLoading(true);
    setError(null);
    setPatientInfo(null);

    if (cancelSourceRef.current) {
      cancelSourceRef.current.cancel('New request started');
    }
    cancelSourceRef.current = axios.CancelToken.source();

    axios
      .get<PatientInfo>(`${process.env.REACT_APP_API_BASE_URL}/patients/${patientId}`, {
        cancelToken: cancelSourceRef.current.token,
      })
      .then((response) => {
        setPatientInfo(response.data);
      })
      .catch((error) => {
        if (axios.isCancel(error)) {
          // ignore cancel
          return;
        }

        if (error.response) {
          switch (error.response.status) {
            case 401:
              setError('Unauthorized access - please login to continue.');
              break;
            case 403:
              setError('Forbidden - you do not have permission.');
              break;
            case 404:
              setError('Patient not found.');
              break;
            default:
              setError('Unable to load patient information.');
              break;
          }
        } else {
          setError('Network error - please check your connection.');
        }
      })
      .finally(() => {
        setLoading(false);
      });

    return () => {
      if (cancelSourceRef.current) {
        cancelSourceRef.current.cancel('Component unmounted');
      }
    };
  }, [patientId]);

  const handleSuccess = useCallback(() => {
    alert('Payment recorded successfully.');
  }, []);

  if (!patientId) {
    return <div role="alert">Invalid patient identifier.</div>;
  }

  if (loading) {
    return <div role="status">Loading patient information...</div>;
  }

  if (error) {
    return (
      <div role="alert" className="error-message">
        {error}
      </div>
    );
  }

  if (!patientInfo) {
    return <div role="alert">No patient data available.</div>;
  }

  return (
    <main className="payment-collection-page">
      <h1>Payment Collection for {patientInfo.name}</h1>
      <PaymentCollectionForm
        patientId={patientInfo.id}
        patientStatus={patientInfo.status}
        exemptions={patientInfo.exemptions}
        onSuccess={handleSuccess}
      />
    </main>
  );
};
