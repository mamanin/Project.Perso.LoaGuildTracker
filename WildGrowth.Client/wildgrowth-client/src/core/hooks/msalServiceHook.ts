import { useAccount, useMsal } from "@azure/msal-react";
import { msalConfig } from "../configs/msalConfig.ts";
import localStorageConfig from "../configs/localStorageConfig.ts";

const useMsalService = () => {
  const { accounts, instance } = useMsal();
  const account = useAccount();

  const loginRequest = {
    scopes: msalConfig.scopes
  };

  const logoutRequest = {
    account: account,
    postLogoutRedirectUri: import.meta.env.VITE_APP_URL
  };

  const login = async () => {
    await instance.loginRedirect(loginRequest);
  };

  const initializeAccount = async () => {
    const current = accounts
      .find((u) => u.environment === msalConfig.b2cPolicies.authorityDomain) ?? null;

    if (!current) await logout();

    instance.setActiveAccount(current);
  };

  const acquireToken = async () => {
    await instance.initialize();

    console.log("Acquiring token silently...");

    try {
      const authResult = await instance.acquireTokenSilent(loginRequest);

      localStorage.setItem(localStorageConfig.tokenKey, authResult.accessToken);

      return authResult.accessToken;
    } catch (error) {
      console.error("Failed to acquire token silently:", error);
      await logout();
    }
  };

  const logout = async () => {
    localStorage.removeItem(localStorageConfig.tokenKey);
    await instance.logoutRedirect(logoutRequest);
  };

  return {
    login,
    acquireToken,
    initializeAccount,
    logout
  };
};

export default useMsalService;
