import { useAccount, useMsal } from "@azure/msal-react";
import { msalConfig } from "../configs/msalConfig.ts";

const useMsalService = () => {
  const { accounts, instance } = useMsal();
  const account = useAccount();

  const tokenRequest = {
    scopes: msalConfig.scopes,
  };

  const logoutRequest = {
    account: account,
    postLogoutRedirectUri: import.meta.env.VITE_APP_URL,
  };

  const initializeAccount = async () => {
    const current = accounts
      .find((u) => u.environment === msalConfig.b2cPolicies.authorityDomain) ?? null;

    instance.setActiveAccount(current);

    if (!current) await logout();

    if (current?.idToken) {
      localStorage.setItem(msalConfig.tokenKey, current.idToken);
      return;
    }

    await acquireToken();
  };

  const acquireToken = async () => {
    console.log("Acquiring token silently...");

    try {
      const authResult = await instance.acquireTokenSilent(tokenRequest);

      localStorage.setItem(msalConfig.tokenKey, authResult.idToken);

      return authResult.idToken;
    } catch (error) {
      console.error("Failed to acquire token silently:", error);
      await logout();
    }
  };

  const logout = async () => {
    localStorage.removeItem(msalConfig.tokenKey);
    await instance.logoutRedirect(logoutRequest);
  };

  return {
    tokenRequest,
    logoutRequest,
    initializeAccount,
    acquireToken,
    logout,
  };
};

export default useMsalService;
