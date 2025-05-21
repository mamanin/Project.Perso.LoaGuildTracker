import { useAccount, useMsal } from "@azure/msal-react";
import { msalConfig } from "../../configs/msalConfig.ts";
import localStorageConfig from "../../configs/localStorageConfig.ts";
import { useCallback, useMemo } from "react";

const useMsalService = () => {
  const { accounts, instance } = useMsal();
  const account = useAccount();

  const loginRequest = useMemo(() => ({
    scopes: msalConfig.scopes
  }), []);

  const logoutRequest = useMemo(() => ({
    account: account,
    postLogoutRedirectUri: document.location.origin
  }), [account]);
  
  const login = useCallback(async () => {
    await instance.loginRedirect(loginRequest);
  }, [instance, loginRequest]);
  
  const logout = useCallback(async () => {
    localStorage.removeItem(localStorageConfig.tokenKey);
    await instance.logoutRedirect(logoutRequest);
  }, [instance, logoutRequest]);

  const initializeAccount = useCallback(async () => {
    const current = accounts
      .find((u) => u.environment === msalConfig.b2cPolicies.authorityDomain) ?? null;

    if (!current)
      await logout();

    instance.setActiveAccount(current);
  }, [accounts, instance, logout]);

  const acquireToken = useCallback(async () => {
    await instance
      .initialize();

    try {
      console.log("Acquiring token silently...");
      const authResult = await instance
        .acquireTokenSilent(loginRequest);

      localStorage.setItem(localStorageConfig.tokenKey, authResult.accessToken);
    } catch (error) {
      console.error("Failed to acquire token silently:", error);
      await logout();
    }
  }, [instance, loginRequest, logout]);

  return {
    login,
    acquireToken,
    initializeAccount,
    logout
  };
};

export default useMsalService;
