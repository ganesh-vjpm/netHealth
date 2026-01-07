import { faker } from '@faker-js/faker';

// Random data generation utilities
export class RandomUtils {
  /**
   * Generate a random first name
   */
  static generateFirstName(): string {
    return faker.person.firstName().replace(/'/g, "");
  }

  /**
   * Generate a random last name
   */
  static generateLastName(): string {
    return faker.person.lastName().replace(/'/g, "");
  }

  /**
   * Generate a random full name
   */
  static generateFullName(): string {
    return faker.person.fullName();
  }

}
