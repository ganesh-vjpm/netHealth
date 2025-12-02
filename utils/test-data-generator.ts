import { faker } from '@faker-js/faker';

export class TestDataGenerator {
  /**
   * Generate random patient data
   */
  static generatePatient() {
    return {
      mrn: `MRN-${faker.string.numeric(6)}`,
      firstName: faker.person.firstName(),
      lastName: faker.person.lastName(),
      dob: faker.date.birthdate({ min: 18, max: 90, mode: 'age' }).toISOString().split('T')[0],
      gender: faker.helpers.arrayElement(['Male', 'Female', 'Other']),
      ssn: faker.string.numeric(9),
      phone: faker.phone.number('###-###-####'),
      email: faker.internet.email(),
      address: {
        street: faker.location.streetAddress(),
        city: faker.location.city(),
        state: faker.location.state({ abbreviated: true }),
        zip: faker.location.zipCode('#####'),
      },
    };
  }

  /**
   * Generate encounter note data
   */
  static generateEncounterNote() {
    return {
      date: faker.date.recent().toISOString().split('T')[0],
      chiefComplaint: faker.helpers.arrayElement([
        'Routine follow-up',
        'Acute pain management',
        'Medication review',
        'Annual physical exam',
      ]),
      diagnosis: faker.helpers.arrayElement([
        'Type 2 Diabetes Mellitus',
        'Hypertension',
        'Lower back pain',
        'Upper respiratory infection',
      ]),
      treatment: faker.lorem.sentence(),
      notes: faker.lorem.paragraph(),
    };
  }

  /**
   * Generate appointment data
   */
  static generateAppointment() {
    return {
      type: faker.helpers.arrayElement(['Follow-up', 'New Patient', 'Consultation', 'Procedure']),
      date: faker.date.future().toISOString().split('T')[0],
      time: faker.date.future().toTimeString().substring(0, 5),
      duration: faker.helpers.arrayElement([15, 30, 45, 60]),
      location: faker.helpers.arrayElement(['Main Clinic', 'Outpatient Center', 'Specialty Clinic']),
      provider: `Dr. ${faker.person.fullName()}`,
    };
  }

  /**
   * Generate unique identifier
   */
  static generateUniqueId(prefix: string = 'TEST'): string {
    return `${prefix}-${Date.now()}-${faker.string.alphanumeric(6).toUpperCase()}`;
  }
}
