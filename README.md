# NetHealth xFit Test Automation Framework

A comprehensive end-to-end test automation framework for NetHealth xFit built with [Playwright](https://playwright.dev/) and TypeScript. This framework provides robust testing capabilities for clinical document workflows, API testing, and UI validation across multiple browsers and environments.

## 🎯 Overview

This framework enables automated testing of NetHealth's xFit platform with focus on:
- **Clinical Document Workflows**: Automated testing of 45+ clinical document types including assessments, evaluations, and patient forms
- **Document Viewer Validation**: Comprehensive verification of document creation, saving, and rendering
- **Multi-Environment Support**: Seamless testing across dev, staging, and production environments
- **Cross-Browser Testing**: Full compatibility with Chromium, Firefox, and WebKit
- **API & UI Testing**: Integrated testing capabilities for both API endpoints and user interfaces

## 📋 Prerequisites

Before setting up the framework, ensure you have:

- **Node.js** (v18 or higher)
- **npm** or **yarn** package manager
- **Git** for version control
- **Visual Studio Code** (recommended)
- Access credentials for NetHealth xFit environments

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://dev.azure.com/nethealth/xfit/_git/NetHealth.xfit.Tests.Automation
cd NetHealth.xfit.Tests.Automation
```

### 2. Install Dependencies

```bash
npm install
```

### 3. Install Playwright Browsers

```bash
npm run install:browsers
```

### 4. Configure Environment

Set up environment-specific configurations in the `config/` directory:
- `dev.config.ts` - Development environment
- `staging.config.ts` - Staging environment  
- `prod.config.ts` - Production environment

Update user credentials in `data/{environment}/users.json` files.

## 🏗️ Project Structure

```
NetHealth.xfit.Tests.Automation/
├── tests/                      # Test specifications
│   ├── docViewer/             # Document viewer tests
│   ├── api/                   # API tests
│   └── seed.spec.ts           # Data seeding tests
├── pages/                      # Page Object Models
│   ├── base.page.ts           # Base page class
│   ├── login.page.ts          # Login page
│   └── redoc.ts               # Document page
├── fixtures/                   # Custom Playwright fixtures
│   ├── auth.fixture.ts        # Authentication fixtures
│   ├── data.fixture.ts        # Test data fixtures
│   └── index.ts               # Fixture exports
├── utils/                      # Utility functions
│   ├── randomUtils.ts         # Random data generators
│   └── test-data-generator.ts # Test data generation
├── config/                     # Environment configurations
├── data/                       # Test data per environment
├── auth/                       # Authentication states
├── specs/                      # Test documentation
├── playwright.config.ts        # Playwright configuration
├── global-setup.ts            # Global test setup
└── global-teardown.ts         # Global test cleanup
```

## 🧪 Running Tests

### Run All Tests

```bash
npm test
```

### Run Tests by Environment

```bash
npm run test:dev         # Development environment
npm run test:staging     # Staging environment
npm run test:prod        # Production environment
```

### Run Tests by Category

```bash
npm run test:smoke       # Smoke tests only
npm run test:regression  # Regression tests
npm run test:api         # API tests only
```

### Run Tests by Browser

```bash
npm run test:chromium    # Chrome/Edge browser
npm run test:firefox     # Firefox browser
npm run test:webkit      # Safari browser
```

### Interactive Testing

```bash
npm run test:ui          # Playwright UI mode
npm run test:headed      # Run with browser visible
npm run test:debug       # Debug mode
```

### Generate Test Code

```bash
npm run codegen          # Open Playwright Codegen
```

## 📊 Test Reports

After test execution, view reports:

### Playwright HTML Report
```bash
npm run report           # Open Playwright HTML report
```

### Allure Reports

Allure provides rich, interactive test reports with detailed analytics.

#### Generate and Open Allure Report
```bash
npm run report:allure    # Generate and open Allure report in browser
```

#### Generate Report Only (without opening)
```bash
npm run report:allure:generate   # Generate report to allure-report/
```

#### Open Existing Report
```bash
npm run report:allure:open       # Open previously generated report
```

#### Allure Report Features
- **Dashboard**: Overview of test execution with pass/fail statistics
- **Suites**: Tests organized by test suites and categories
- **Timeline**: Visual timeline of test execution
- **Behaviors**: Tests grouped by features and stories
- **Categories**: Automatic categorization of failures
- **Graphs**: Trend analysis and history charts

Reports are generated in:
- `playwright-report/` - Playwright HTML reports
- `allure-results/` - Allure raw results (JSON)
- `allure-report/` - Allure HTML reports
- `test-results/` - JSON and JUnit XML reports

## 🎭 Test Tags

Tests are organized using tags for better filtering:

- `@smoke` - Critical path tests
- `@regression` - Full regression suite
- `@critical` - Business-critical scenarios
- `@ai-generated` - AI-generated test cases
- `@api` - API-specific tests
- `@prod-safe` - Safe to run in production

## 🔐 Authentication

The framework uses persistent authentication states stored in the `auth/` directory:
- `clinician-auth.json` - Default clinician credentials
- Automatically generated during global setup
- Shared across tests for efficiency

## 🛠️ Development

### Adding New Tests

1. Create test file in appropriate directory under `tests/`
2. Use fixtures for common setup (authentication, test data)
3. Follow Page Object Model pattern
4. Add appropriate test tags
5. Document in `specs/` directory

### Adding New Page Objects

1. Create page class in `pages/` extending `BasePage`
2. Define locators and methods
3. Follow naming conventions
4. Export from appropriate index file

### Adding Test Data

1. Add data to environment-specific JSON files in `data/`
2. Use `test-data-generator.ts` for dynamic data
3. Leverage Faker.js for realistic test data

## 📝 Best Practices

- **Use Fixtures**: Leverage custom fixtures for reusable setup
- **Page Objects**: Keep locators and actions in page classes
- **Test Independence**: Each test should be independently runnable
- **Meaningful Tags**: Tag tests appropriately for filtering
- **Clean Data**: Use seed scripts for test data preparation
- **Assertions**: Use Playwright's auto-waiting assertions
- **Debugging**: Use Playwright Inspector for troubleshooting

## 🔄 CI/CD Integration

The framework is integrated with Azure Pipelines via `azure-pipelines.yml`:
- Automated test execution on commits
- Parallel test execution
- Automatic retry on failures
- Test report publishing
- Environment-specific deployments

## 🐛 Troubleshooting

### Browser Installation Issues
```bash
npm run install:browsers
```

### Authentication Failures
- Verify credentials in `data/{env}/users.json`
- Delete `auth/` directory and re-run tests
- Check environment configuration

### Test Timeouts
- Adjust timeouts in `playwright.config.ts`
- Check network connectivity
- Verify environment availability

## 📚 Additional Resources

- [Playwright Documentation](https://playwright.dev/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
- [NetHealth xFit Documentation](https://dev.azure.com/nethealth/xfit)
- [Framework Setup Guide](NetHealth-Playwright-Framework-Setup-Guide%20(1).md)

## 👥 Contributing

1. Create a feature branch from `main`
2. Make your changes following coding standards
3. Write/update tests for your changes
4. Ensure all tests pass locally
5. Submit a pull request with detailed description
6. Wait for code review approval

## 📧 Support

For questions or issues:
- Create an issue in Azure DevOps
- Contact the QE Team
- Refer to internal documentation

## 📄 License

Copyright © 2025 NetHealth. All rights reserved.

---

**Version**: 1.0.0  
**Last Updated**: December 2, 2025  
**Maintained By**: NetHealth QE Team