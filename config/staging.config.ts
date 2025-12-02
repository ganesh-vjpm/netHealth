export default {
  name: 'Staging',
  baseURL: process.env.STAGING_BASE_URL || 'https://staging.nethealth.com',
  apiURL: process.env.STAGING_API_URL || 'https://api-staging.nethealth.com',
  timeout: 30000,
  retries: 2,
  users: {
    admin: {
      username: process.env.STAGING_ADMIN_USER || 'admin@nethealth.com',
      password: process.env.STAGING_ADMIN_PASS || '',
    },
    clinician: {
      username: process.env.STAGING_CLINICIAN_USER || 'clinician@nethealth.com',
      password: process.env.STAGING_CLINICIAN_PASS || '',
    },
  },
};
