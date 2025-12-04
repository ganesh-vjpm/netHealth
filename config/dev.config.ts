export default {
  name: 'Development',
  baseURL: process.env.DEV_BASE_URL || 'https://redoc-integration.nhsinc.com/',
  apiURL: process.env.DEV_API_URL || 'https://api-dev.nethealth.com',
  timeout: 30000,
  retries: 1,
  users: {
    admin: {
      username: process.env.DEV_ADMIN_USER || 'mganesh',
      password: process.env.DEV_ADMIN_PASS || 'Simplify!123',
    },
    clinician: {
      username: process.env.DEV_CLINICIAN_USER || 'mganesh',
      password: process.env.DEV_CLINICIAN_PASS || 'Simplify!123',
    },
  },
};
