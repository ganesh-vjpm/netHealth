export default {
  name: 'Development',
  baseURL: process.env.DEV_BASE_URL || 'https://dev.nethealth.com',
  apiURL: process.env.DEV_API_URL || 'https://api-dev.nethealth.com',
  timeout: 30000,
  retries: 1,
  users: {
    admin: {
      username: process.env.DEV_ADMIN_USER || 'admin@nethealth.com',
      password: process.env.DEV_ADMIN_PASS || '',
    },
    clinician: {
      username: process.env.DEV_CLINICIAN_USER || 'clinician@nethealth.com',
      password: process.env.DEV_CLINICIAN_PASS || '',
    },
  },
};
