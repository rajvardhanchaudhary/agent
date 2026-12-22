import React, { FC, useState, useCallback, ChangeEvent, FormEvent } from 'react';
import { DiagnosisStatusDropdown, DiagnosisStatus } from './DiagnosisStatusDropdown';
import DOMPurify from 'dompurify';

interface DiagnosisEntryFormProps {
  clinicalRecordId: string;
  onSubmit: (data: {
    code: string;
    description: string;
    status: DiagnosisStatus;
    clinicalRecordId: string;
  }) => Promise<boolean>;
  disabled?: boolean;
}

export const DiagnosisEntryForm: FC<DiagnosisEntryFormProps> = ({ clinicalRecordId, onSubmit, disabled }) => {
  const [code, setCode] = useState<string>('');
  const [description, setDescription] = useState<string>('');
  const [status, setStatus] = useState<DiagnosisStatus>('active');
  const [submitting, setSubmitting] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const sanitizeInput = (input: string): string => {
    // Use DOMPurify to sanitize input to prevent XSS
    return DOMPurify.sanitize(input).trim();
  };

  const handleCodeChange = useCallback((e: ChangeEvent<HTMLInputElement>) => {
    setCode(sanitizeInput(e.target.value));
  }, []);

  const handleDescriptionChange = useCallback((e: ChangeEvent<HTMLInputElement>) => {
    setDescription(sanitizeInput(e.target.value));
  }, []);

  const handleStatusChange = useCallback((newStatus: DiagnosisStatus) => {
    setStatus(newStatus);
  }, []);

  const handleSubmit = useCallback(
    async (e: FormEvent<HTMLFormElement>) => {
      e.preventDefault();

      // Validation: length and empty check
      if (!code) {
        setError('Code is required and cannot be empty.');
        return;
      }
      if (code.length > 20) {
        setError('Code cannot exceed 20 characters.');
        return;
      }
      if (!description) {
        setError('Description is required and cannot be empty.');
        return;
      }
      if (description.length > 2000) {
        setError('Description cannot exceed 2000 characters.');
        return;
      }

      setError(null);
      setSubmitting(true);
      const success = await onSubmit({
        code,
        description,
        status,
        clinicalRecordId,
      });
      if (success) {
        setCode('');
        setDescription('');
        setStatus('active');
      } else {
        setError('Failed to add diagnosis.');
      }
      setSubmitting(false);
    },
    [code, description, status, clinicalRecordId, onSubmit]
  );

  return (
    <form onSubmit={handleSubmit} aria-label="Diagnosis entry form">
      <div>
        <label htmlFor="diag-code">Code</label>
        <input
          type="text"
          id="diag-code"
          value={code}
          onChange={handleCodeChange}
          disabled={disabled || submitting}
          required
          maxLength={20}
        />
      </div>
      <div>
        <label htmlFor="diag-desc">Description</label>
        <input
          type="text"
          id="diag-desc"
          value={description}
          onChange={handleDescriptionChange}
          disabled={disabled || submitting}
          required
          maxLength={2000}
        />
      </div>
      <div>
        <label htmlFor="diag-status">Status</label>
        <DiagnosisStatusDropdown value={status} onChange={handleStatusChange} disabled={disabled || submitting} />
      </div>
      <div>
        <button type="submit" disabled={disabled || submitting} aria-disabled={disabled || submitting}>
          {submitting ? 'Saving...' : 'Add Diagnosis'}
        </button>
      </div>
      {error && <div role="alert" style={{ color: 'red' }}>{error}</div>}
    </form>
  );
};
