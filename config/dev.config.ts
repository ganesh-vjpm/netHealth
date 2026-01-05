export default {
  name: 'Development',
  // Application-specific configurations
  redoc: {
    baseURL: process.env.REDOC_BASE_URL || 'https://redoc-integration.nhsinc.com/',
    users: {
      admin: {
        username: process.env.REDOC_ADMIN_USER || 'mganesh',
        password: process.env.REDOC_ADMIN_PASS || 'Simplify!1234',
      }
    },
  },
  wc: {
    baseURL: process.env.WC_BASE_URL || 'https://wc-integration.nhsinc.com/',
    users: {
      admin: {
        username: process.env.WC_ADMIN_USER || 'pbiswas',
        password: process.env.WC_ADMIN_PASS || 'Simplify!1234',
      }
    },
  },
  timeout: 30000,
  retries: 1,
};
