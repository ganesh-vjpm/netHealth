export default {
  name: 'Development',
  // Legacy properties for backward compatibility
  baseURL: process.env.REDOC_BASE_URL || 'https://redoc-integration.nhsinc.com/',
  apiURL: process.env.REDOC_API_URL || 'https://redoc-integration.nhsinc.com/api',
  users: {
    admin: {
      username: process.env.REDOC_ADMIN_USER || 'mganesh',
      password: process.env.REDOC_ADMIN_PASS || 'Simplify!1234',
    },
    clinician: {
      username: process.env.REDOC_CLINICIAN_USER || 'mganesh',
      password: process.env.REDOC_CLINICIAN_PASS || 'Simplify!1234',
    },
  },
  // Application-specific configurations
  redoc: {
    baseURL: process.env.REDOC_BASE_URL || 'https://redoc-integration.nhsinc.com/',
    apiURL: process.env.REDOC_API_URL || 'https://redoc-integration.nhsinc.com/api',
    users: {
      admin: {
        username: process.env.REDOC_ADMIN_USER || 'mganesh',
        password: process.env.REDOC_ADMIN_PASS || 'Simplify!1234',
      },
      clinician: {
        username: process.env.REDOC_CLINICIAN_USER || 'mganesh',
        password: process.env.REDOC_CLINICIAN_PASS || 'Simplify!1234',
      },
    },
  },
  wc: {
    baseURL: process.env.WC_BASE_URL || 'https://wc-integration.nhsinc.com/',
    apiURL: process.env.WC_API_URL || 'https://wc-integration.nhsinc.com/api',
    users: {
      admin: {
        username: process.env.WC_ADMIN_USER || '',
        password: process.env.WC_ADMIN_PASS || '',
      },
      clinician: {
        username: process.env.WC_CLINICIAN_USER || '',
        password: process.env.WC_CLINICIAN_PASS || '',
      },
    },
  },
  timeout: 30000,
  retries: 1,
};
