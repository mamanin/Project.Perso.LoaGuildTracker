import { Configuration, LogLevel } from '@azure/msal-browser';

const b2cPolicies = {
  names: {
    signUpSignIn: 'B2C_1_SignUpSignIn'
  },
  authorities: {
    signUpSignIn: {
      authority: 'https://wildgrowth.b2clogin.com/wildgrowth.onmicrosoft.com/B2C_1_SignUpSignIn'
    }
  },
  authorityDomain: 'wildgrowth.b2clogin.com'
};

const config: Configuration = {
  auth: {
    clientId: '1a59f498-e485-4049-bbd5-7ba2f0ccc827',
    authority: b2cPolicies.authorities.signUpSignIn.authority,
    knownAuthorities: [b2cPolicies.authorityDomain],
    redirectUri: 'http://localhost:5173'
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

export const msalConfig = {
  b2cPolicies,
  config
};
