import { useCallback, useEffect, useState } from "react";
import { InteractionStatus } from "@azure/msal-browser";
import routesConfig from "../../configs/routesConfig.ts";
import useMsalService from "./msalServiceHook.ts";
import { useAccount, useIsAuthenticated, useMsal } from "@azure/msal-react";
import { useSelector } from "react-redux";
import { RootState } from "../../stores/store.ts";
import useFetchUser from "../user/fetchUserHook.ts";
import AppRoutes from "../../routes/features/AppRoutes.tsx";

const useAppGuard = () => {
  const { fetch: getUser } = useFetchUser();
  const { acquireToken, initializeAccount } = useMsalService();
  const { accounts, instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();

  const { user } = useSelector((state: RootState) => state.userState);
  const [canRender, setCanRender] = useState<boolean>(false);

  const inLocation = useCallback(
    (path: string) => window.location.href.includes(path),
    []
  );

  const redirectTo = useCallback(
    (path: string) => {
      console.log(`Redirecting to ${path}...`);
      window.location.href = path;
    },
    []
  );

  const startRendering = useCallback(
    () => {
      console.log('Starting app rendering...');
      setCanRender(true);
    },
    []
  );

  const stopRendering = useCallback(
    () => {
      console.log('Stopping app rendering...');
      setCanRender(false);
    },
    []
  );

  useEffect(() => {
    if (inProgress !== InteractionStatus.None) {
      console.log('Waiting for authentication...');
      return;
    }

    if (isAuthenticated) {
      initializeAccount();
      return;
    }

    console.log("isAuthenticated", isAuthenticated);
    console.log("instance", instance);
    console.log("accounts", accounts);

    if (inLocation(`/${routesConfig.AUTH.LOGIN}`)) {
      startRendering();
      return;
    }

    redirectTo(`/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.LOGIN}`);

    return () => stopRendering();
  }, [inProgress, isAuthenticated, accounts, instance, initializeAccount, inLocation, redirectTo, startRendering, stopRendering]);

  useEffect(() => {
    if (!account)
      return;

    acquireToken()
      .then(() => getUser());
  }, [account, acquireToken, getUser]);

  useEffect(() => {
    if (!user)
      return;

    if (!inLocation(`/${routesConfig.APP.BASE}`)) {
      redirectTo(AppRoutes.find(x => x.index)?.path ?? '/');
      return;
    }

    startRendering();
  }, [inLocation, redirectTo, startRendering, user]);

  return {
    canRender
  };
};

export default useAppGuard;
