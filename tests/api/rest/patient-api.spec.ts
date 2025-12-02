import { test, expect } from '@playwright/test';

const ENV = process.env.ENV || 'dev';
const envConfig = require(`../../../config/${ENV}.config`).default;

test.describe('Patient API Tests @api @patient-intake', () => {
  let apiContext: any;
  let authToken: string;

  test.beforeAll(async ({ playwright }) => {
    // Create API context
    apiContext = await playwright.request.newContext({
      baseURL: envConfig.apiURL,
      extraHTTPHeaders: {
        'Content-Type': 'application/json',
      },
    });

    // Authenticate and get token
    const response = await apiContext.post('/auth/login', {
      data: {
        username: envConfig.users.clinician.username,
        password: envConfig.users.clinician.password,
      },
    });

    expect(response.ok()).toBeTruthy();
    const body = await response.json();
    authToken = body.token;
  });

  test.afterAll(async () => {
    await apiContext.dispose();
  });

  test('create patient via API @smoke @api @functional', async () => {
    const patientData = {
      firstName: 'John',
      lastName: 'Doe',
      dob: '1980-01-15',
      gender: 'Male',
      mrn: `MRN-${Date.now()}`,
    };

    const response = await apiContext.post('/api/v1/patients', {
      headers: {
        Authorization: `Bearer ${authToken}`,
      },
      data: patientData,
    });

    expect(response.ok()).toBeTruthy();
    expect(response.status()).toBe(201);

    const body = await response.json();
    expect(body).toHaveProperty('id');
    expect(body.firstName).toBe(patientData.firstName);
    expect(body.lastName).toBe(patientData.lastName);
  });

  test('get patient by ID @regression @api @functional', async () => {
    // Create patient first
    const createResponse = await apiContext.post('/api/v1/patients', {
      headers: { Authorization: `Bearer ${authToken}` },
      data: {
        firstName: 'Jane',
        lastName: 'Smith',
        dob: '1992-05-22',
        gender: 'Female',
        mrn: `MRN-${Date.now()}`,
      },
    });

    const createdPatient = await createResponse.json();

    // Get patient by ID
    const getResponse = await apiContext.get(`/api/v1/patients/${createdPatient.id}`, {
      headers: { Authorization: `Bearer ${authToken}` },
    });

    expect(getResponse.ok()).toBeTruthy();
    const patient = await getResponse.json();
    expect(patient.id).toBe(createdPatient.id);
    expect(patient.firstName).toBe('Jane');
  });
});
