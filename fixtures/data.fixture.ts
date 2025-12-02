import { test as base } from '@playwright/test';
import { TestDataGenerator } from '../utils/test-data-generator';
import testData from '../data/dev/test-data.json';
import users from '../data/dev/users.json';

type DataFixtures = {
  testData: typeof testData;
  users: typeof users;
  patientData: ReturnType<typeof TestDataGenerator.generatePatient>;
  encounterData: ReturnType<typeof TestDataGenerator.generateEncounterNote>;
  appointmentData: ReturnType<typeof TestDataGenerator.generateAppointment>;
};

export const test = base.extend<DataFixtures>({
  // Static test data from JSON
  testData: async ({}, use) => {
    await use(testData);
  },

  // User data from JSON
  users: async ({}, use) => {
    await use(users);
  },

  // Dynamic patient data
  patientData: async ({}, use) => {
    const patient = TestDataGenerator.generatePatient();
    await use(patient);
  },

  // Dynamic encounter data
  encounterData: async ({}, use) => {
    const encounter = TestDataGenerator.generateEncounterNote();
    await use(encounter);
  },

  // Dynamic appointment data
  appointmentData: async ({}, use) => {
    const appointment = TestDataGenerator.generateAppointment();
    await use(appointment);
  },
});

export { expect } from '@playwright/test';
