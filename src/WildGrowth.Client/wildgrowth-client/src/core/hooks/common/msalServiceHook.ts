import constantsConfig from "@/core/configs/constantsConfig";
import { msalConfig } from "@/core/configs/msalConfig";
import { useAccount, useMsal } from "@azure/msal-react";

const useMsalService = () => {
  const { accounts, instance } = useMsal();
  const account = useAccount();

  const loginRequest = ({
    scopes: msalConfig.scopes
  });

  const logoutRequest = ({
    account: account,
    postLogoutRedirectUri: document.location.origin
  });

  const login = async () => {
    await instance.loginRedirect(loginRequest);
  };

  const logout = async () => {
    localStorage.removeItem(constantsConfig.localStorage.tokenKey);
    await instance.logoutRedirect(logoutRequest);
  };

  const initializeAccount = async () => {
    const current = accounts
      .find((u) => u.environment === msalConfig.b2cPolicies.authorityDomain) ?? null;

    if (!current)
      await logout();

    instance.setActiveAccount(current);
  };

  const acquireToken = async () => {
    await instance
      .initialize();

    try {
      console.log("Acquiring token silently...");
      const authResult = await instance
        .acquireTokenSilent(loginRequest);

      localStorage.setItem(constantsConfig.localStorage.tokenKey, authResult.accessToken);
    } catch (error) {
      console.error("Failed to acquire token silently:", error);
      await logout();
    }
  };

  return {
    login,
    acquireToken,
    initializeAccount,
    logout
  };
};

export default useMsalService;
