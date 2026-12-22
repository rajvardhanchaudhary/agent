import { useState, useCallback, useEffect, useRef } from 'react';
import { registerPatient, RegistrationData, RegistrationResponse } from '../api/registrationApi';
import axios, { CancelTokenSource } from 'axios';

interface UseRegistrationFormReturn {
  formData: RegistrationData;
  setFormData: React.Dispatch<React.SetStateAction<RegistrationData>>;
  errors: Partial<Record<keyof RegistrationData, string>>;
  isLoading: boolean;
  successResponse: RegistrationResponse | null;
  errorMessage: string | null;
  validateForm: () => boolean;
  submitForm: () => Promise<void>;
}

const maxLengths: Record<keyof RegistrationData, number> = {
  firstName: 50,
  lastName: 50,
  dateOfBirth: 10, // yyyy-mm-dd
  gender: 6, // max length of 'female'
  contactNumber: 15,
  email: 100,
  address: 200,
  registrationMode: 7,
};

const defaultFormData: RegistrationData = {
  firstName: '',
  lastName: '',
  dateOfBirth: '',
  gender: 'other',
  contactNumber: '',
  email: '',
  address: '',
  registrationMode: 'online'
};

const emailRegex = /^[\w-.]+@([\w-]+\.)+[\w-]{2,4}$/;
const phoneRegex = /^[0-9]{7,15}$/;

export const useRegistrationForm = (): UseRegistrationFormReturn => {
  const [formData, setFormData] = useState<RegistrationData>(defaultFormData);
  const [errors, setErrors] = useState<Partial<Record<keyof RegistrationData, string>>>({});
  const [isLoading, setIsLoading] = useState(false);
  const [successResponse, setSuccessResponse] = useState<RegistrationResponse | null>(null);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  const cancelTokenRef = useRef<CancelTokenSource | null>(null);

  const validateForm = useCallback((): boolean => {
    const validationErrors: Partial<Record<keyof RegistrationData, string>> = {};

    // Trim all relevant string fields
    const firstName = formData.firstName.trim();
    const lastName = formData.lastName.trim();
    const contactNumber = formData.contactNumber.trim();
    const email = formData.email?.trim() ?? '';
    const address = formData.address?.trim() ?? '';

    if (!firstName) {
      validationErrors.firstName = 'First name is required';
    } else if (firstName.length > maxLengths.firstName) {
      validationErrors.firstName = `First name cannot exceed ${maxLengths.firstName} characters`;
    }

    if (!lastName) {
      validationErrors.lastName = 'Last name is required';
    } else if (lastName.length > maxLengths.lastName) {
      validationErrors.lastName = `Last name cannot exceed ${maxLengths.lastName} characters`;
    }

    if (!formData.dateOfBirth) {
      validationErrors.dateOfBirth = 'Date of birth is required';
    } else {
      const dob = new Date(formData.dateOfBirth);
      if (isNaN(dob.getTime())) {
        validationErrors.dateOfBirth = 'Invalid date of birth';
      } else if (dob > new Date()) {
        validationErrors.dateOfBirth = 'Date of birth cannot be in the future';
      }
    }

    if (!['male', 'female', 'other'].includes(formData.gender)) {
      validationErrors.gender = 'Gender is required';
    }

    if (!contactNumber) {
      validationErrors.contactNumber = 'Contact number is required';
    } else if (contactNumber.length > maxLengths.contactNumber) {
      validationErrors.contactNumber = `Contact number cannot exceed ${maxLengths.contactNumber} digits`;
    } else if (!phoneRegex.test(contactNumber)) {
      validationErrors.contactNumber = 'Contact number is invalid';
    }

    if (email) {
      if (email.length > maxLengths.email) {
        validationErrors.email = `Email cannot exceed ${maxLengths.email} characters`;
      } else if (!emailRegex.test(email)) {
        validationErrors.email = 'Email is invalid';
      }
    }

    if (address && address.length > maxLengths.address) {
      validationErrors.address = `Address cannot exceed ${maxLengths.address} characters`;
    }

    setErrors(validationErrors);
    return Object.keys(validationErrors).length === 0;
  }, [formData]);

  const submitForm = useCallback(async (): Promise<void> => {
    if (!validateForm()) {
      return;
    }

    setIsLoading(true);
    setErrorMessage(null);
    setSuccessResponse(null);

    cancelTokenRef.current?.cancel('Operation canceled due to new request.');
    cancelTokenRef.current = axios.CancelToken.source();

    // Prepare trimmed form data
    const trimmedFormData: RegistrationData = {
      ...formData,
      firstName: formData.firstName.trim(),
      lastName: formData.lastName.trim(),
      contactNumber: formData.contactNumber.trim(),
      email: formData.email?.trim() || '',
      address: formData.address?.trim() || '',
    };

    try {
      const response = await registerPatient(trimmedFormData, cancelTokenRef.current);
      setSuccessResponse(response);
    } catch (error) {
      if ((error as Error).message !== 'Request cancelled') {
        setErrorMessage((error as Error).message);
      }
    } finally {
      setIsLoading(false);
    }
  }, [formData, validateForm]);

  useEffect(() => {
    return () => {
      cancelTokenRef.current?.cancel('Component unmounted');
    };
  }, []);

  return {
    formData,
    setFormData,
    errors,
    isLoading,
    successResponse,
    errorMessage,
    validateForm,
    submitForm
  };
};
