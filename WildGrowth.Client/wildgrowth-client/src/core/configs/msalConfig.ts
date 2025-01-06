import { Configuration, LogLevel } from '@azure/msal-browser';

const tokenKey = "token";

const b2cPolicies = {
  names: {
    signUpSignIn: import.meta.env.VITE_AUTH_POLICY_SIGNUP_SIGNIN
  },
  authorities: {
    signUpSignIn: {
      authority: import.meta.env.VITE_AUTH_AUTHORITY
    }
  },
  authorityDomain: import.meta.env.VITE_AUTH_DOMAIN
};

const config: Configuration = {
  auth: {
    clientId: import.meta.env.VITE_AUTH_CLIENT_ID,
    authority: b2cPolicies.authorities.signUpSignIn.authority,
    knownAuthorities: [b2cPolicies.authorityDomain],
    redirectUri: import.meta.env.VITE_APP_URL
  },
  cache: {
    cacheLocation: 'localStorage',
    storeAuthStateInCookie: true
  },
  system: {
    loggerOptions: {
      logLevel: LogLevel.Info
    }
  }
};

const scopes: string[] = [
  `${import.meta.env.VITE_BASE_SCOPE_URL}/WildGrowth.ClientApp`
];

export const msalConfig = {
  tokenKey,
  b2cPolicies,
  config,
  scopes
};
