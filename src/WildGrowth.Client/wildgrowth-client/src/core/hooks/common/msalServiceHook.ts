import { useAccount, useMsal } from '@azure/msal-react';
import { msalConfig } from '@/core/configs/msalConfig';

const useMsalService = () => {
  const { instance } = useMsal();
  const account = useAccount();

  const loginRequest = {
    scopes: msalConfig.scopes,
  };

  const logoutRequest = {
    account: account,
    postLogoutRedirectUri: document.location.origin,
  };

  const login = async () => await instance.loginRedirect(loginRequest);

  const logout = async () => await instance.logoutRedirect(logoutRequest);

  const acquireToken = async () => {
    try {
      const authResult = await instance.acquireTokenSilent(loginRequest);
      return authResult.accessToken;
    } catch (error) {
      await logout();
      throw new Error(`Failed to acquire token silently: ${error}`);
    }
  };

  return {
    acquireToken,
    login,
    logout,
  };
};

export default useMsalService;
