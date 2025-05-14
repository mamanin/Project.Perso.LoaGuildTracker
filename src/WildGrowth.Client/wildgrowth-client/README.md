# WildGrowth Client

This document provides instructions on how to run the WildGrowth client application and details its configuration.

## How to Run

To run the client application locally, ensure you are in this project's root directory (where this README.md is located) and use the following npm commands:

```shell
npm install # If you haven't installed dependencies yet
npm run dev
```
This command will start the Vite development server.

## Configuration

The client application uses a `.env.local` file for local environment-specific configurations. This file is not committed to source control and should be created locally in this directory if it doesn't exist.

**`.env.local`**:

This file typically contains environment variables that override default settings for development.

Example content of `.env.local`:
```bash
VITE_API_URL=https://localhost:7049/api
VITE_AUTH_CLIENT_ID=your_client_id
VITE_AUTH_DOMAIN=your_auth_domain.b2clogin.com
VITE_AUTH_AUTHORITY=https://your_auth_domain.b2clogin.com/your_auth_domain.onmicrosoft.com/$VITE_AUTH_POLICY_SIGNUP_SIGNIN
VITE_AUTH_POLICY_SIGNUP_SIGNIN=B2C_1_SignUpSignIn
VITE_AUTH_BASE_SCOPE_URL=https://your_auth_domain.onmicrosoft.com/api
```

**Key Settings in `.env.local`:**

*   `VITE_API_URL`: The base URL for the backend API.
*   `VITE_AUTH_CLIENT_ID`: The client ID for Azure AD B2C authentication.
*   `VITE_AUTH_DOMAIN`: The domain for Azure AD B2C authentication.
*   `VITE_AUTH_AUTHORITY`: The full authority URL for Azure AD B2C, often constructed using the domain and sign-up/sign-in policy.
*   `VITE_AUTH_POLICY_SIGNUP_SIGNIN`: The name of the Azure AD B2C user flow (policy) for sign-up and sign-in.
*   `VITE_AUTH_BASE_SCOPE_URL`: The base URL for API scopes used in authentication.

**Note:** Ensure your `.env.local` file has the correct values for your development environment. The values shown above are examples and may need to be adjusted.
