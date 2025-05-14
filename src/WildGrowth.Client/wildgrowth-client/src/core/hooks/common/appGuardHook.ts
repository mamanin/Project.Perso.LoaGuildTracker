import { useEffect, useState } from "react";
import { InteractionStatus } from "@azure/msal-browser";
import routesConfig from "../../configs/routesConfig.ts";
import useMsalService from "./msalServiceHook.ts";
import { useAccount, useIsAuthenticated, useMsal } from "@azure/msal-react";
import { useSelector } from "react-redux";
import { RootState } from "../../stores/store.ts";
import useConfigurationGuard from "../config/configurationHook.ts";

const useAppGuard = () => {
  const { loadConfiguration } = useConfigurationGuard();
  const { acquireToken, initializeAccount } = useMsalService();
  const { accounts, instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();
  const { user } = useSelector((state: RootState) => state.userState);

  const [canRender, setCanRender] = useState<boolean>(false);

  useEffect(() => {
    if (inProgress !== InteractionStatus.None) {
      console.log('Waiting for authentication...');
      return;
    }

    if (isAuthenticated) {
      initializeAccount();
      return;
    }

    if (inLocation(`/${routesConfig.AUTH.LOGIN}`)) {
      renderApp();
      return;
    }

    redirectTo(`/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.LOGIN}`);

    return () => setCanRender(false);
  }, [inProgress, isAuthenticated, accounts, instance, initializeAccount]);

  useEffect(() => {
    if (!account)
      return;

    acquireToken()
      .then(() => loadConfiguration());
  }, [account, acquireToken, loadConfiguration]);

  useEffect(() => {
    if (!user)
      return;

    if (!user.pseudo.length && !inLocation(`/${routesConfig.AUTH.REGISTER}`)) {
      redirectTo(`/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.REGISTER}`);
      return;
    } else if (user.pseudo.length && !inLocation(`/${routesConfig.APP.BASE}`)) {
      redirectTo(`/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`);
      return;
    }

    renderApp();
  }, [user]);
  
  const inLocation = (path: string) =>
    window.location.href.includes(path);

  const redirectTo = (path: string) => {
    console.log(`Redirecting to ${path}...`);
    window.location.href = path;
  };

  const renderApp = () => {
    console.log('Ready for rendering...');
    setCanRender(true);
  };

  return {
    canRender
  };
};

export default useAppGuard;
