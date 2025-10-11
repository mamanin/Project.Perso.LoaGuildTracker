import { BrowserCacheLocation, type Configuration, LogLevel } from '@azure/msal-browser';

const b2cPolicies = {
  authorities: {
    signUpSignIn: {
      authority: import.meta.env.VITE_AUTH_AUTHORITY,
    },
  },
  authorityDomain: import.meta.env.VITE_AUTH_DOMAIN,
  names: {
    signUpSignIn: import.meta.env.VITE_AUTH_DISCORD_POLICY,
  },
};

const config: Configuration = {
  auth: {
    authority: b2cPolicies.authorities.signUpSignIn.authority,
    clientId: import.meta.env.VITE_AUTH_CLIENT_ID,
    knownAuthorities: [
      b2cPolicies.authorityDomain,
    ],
    redirectUri: document.location.origin,
  },
  cache: {
    cacheLocation: BrowserCacheLocation.LocalStorage,
  },
  system: {
    loggerOptions: {
      logLevel: LogLevel.Info,
    },
  },
};

const scopes: string[] = [
  `${import.meta.env.VITE_AUTH_BASE_SCOPE_URL}/WildGrowth.ClientApp`,
];

export const msalConfig = {
  b2cPolicies,
  config,
  scopes,
};
