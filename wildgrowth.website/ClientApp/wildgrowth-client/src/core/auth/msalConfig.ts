import { Configuration, LogLevel } from "@azure/msal-browser";

const b2cPolicies = {
  names: {
    signUpSignIn: "B2C_1_SignUpSignIn",
  },
  authorities: {
    signUpSignIn: {
      authority: "https://wildgrowth.b2clogin.com/wildgrowth.onmicrosoft.com/B2C_1_SignUpSignIn",
    }
  },
  authorityDomain: "wildgrowth.b2clogin.com"
};

const config: Configuration = {
  auth: {
    clientId: "5b10ef28-303d-4890-8263-8bc7f19e7be3",
    authority: b2cPolicies.authorities.signUpSignIn.authority,
    knownAuthorities: [b2cPolicies.authorityDomain],
    redirectUri: "http://localhost:5173",
    postLogoutRedirectUri: "http://localhost:5173/app/tracker",
  },
  cache: {
    cacheLocation: "localStorage",
    storeAuthStateInCookie: true,
  },
  system: {
    loggerOptions: {
      logLevel: LogLevel.Info,
    },
  }
};

const loginRequest = {
  scopes: []
};

export default {
  config,
  loginRequest
}
