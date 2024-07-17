import { Configuration, LogLevel } from "@azure/msal-browser";

const b2cPolicies = {
  names: {
    signUpSignIn: "B2C_1_SignUpSignIn",
    forgotPassword: "B2C_1_passwordreset",
  },
  authorities: {
    signUpSignIn: {
      authority: "https://wildgrowth.b2clogin.com/wildgrowth.onmicrosoft.com/B2C_1_SignUpSignIn",
    },
    forgotPassword: {
      authority: "https://wildgrowth.b2clogin.com/wildgrowth.onmicrosoft.com/B2C_1_passwordreset",
    },
  },
  authorityDomain: "wildgrowth.b2clogin.com"
};

const config: Configuration = {
  auth: {
    clientId: "5ec96e86-7ab8-4280-aa41-780e645c9391",
    authority: b2cPolicies.authorities.signUpSignIn.authority,
    knownAuthorities: [b2cPolicies.authorityDomain],
    redirectUri: "http://localhost:5173"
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
  scopes: ["openid"]
};

export default {
  config,
  loginRequest
}
