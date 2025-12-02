export default {
  name: 'Production',
  baseURL: process.env.PROD_BASE_URL || 'https://app.nethealth.com',
  apiURL: process.env.PROD_API_URL || 'https://api.nethealth.com',
  timeout: 30000,
  retries: 3,
  users: {
    admin: {
      username: process.env.PROD_ADMIN_USER || '',
      password: process.env.PROD_ADMIN_PASS || '',
    },
    clinician: {
      username: process.env.PROD_CLINICIAN_USER || '',
      password: process.env.PROD_CLINICIAN_PASS || '',
    },
  },
};
