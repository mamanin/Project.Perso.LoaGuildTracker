import { routesConfig } from "@/core/configs/routesConfig.ts";
import useFetchUser from "@/core/hooks/app/user/fetchUserHook.ts";
import useMsalService from "@/core/hooks/common/msalServiceHook.ts";
import { RootState } from "@/core/stores/store.ts";
import { InteractionStatus } from "@azure/msal-browser";
import { useAccount, useIsAuthenticated, useMsal } from "@azure/msal-react";
import { useCallback, useEffect, useState } from "react";
import { useSelector } from "react-redux";

const useAppGuard = () => {
  const { fetch: getUser } = useFetchUser();
  const { acquireToken, initializeAccount } = useMsalService();
  const { accounts, instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();

  const { user } = useSelector((state: RootState) => state.userState);
  const [canRender, setCanRender] = useState<boolean>(false);

  // TODO: remove this shit and fix react router
  const [shouldRedirect, setShouldRedirect] = useState<string | null>(null);

  const inLocation = useCallback(
    (path: string) => window.location.href.includes(path),
    []
  );

  const redirectTo = useCallback(
    (path: string) => {
      console.log(`Redirecting to ${path}...`);
      setShouldRedirect(path);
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
    if (shouldRedirect) {
      window.location.href = shouldRedirect;
    }
  }, [shouldRedirect]);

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

    if (inLocation(routesConfig.authRoutes["login"].path)) {
      startRendering();
      return;
    }

    redirectTo(routesConfig.authRoutes["login"].path);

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

    if (!inLocation(routesConfig.appRoutes.base.path)) {
      redirectTo(routesConfig.appRoutes["guild-tracker"].path);
      return;
    }

    startRendering();
  }, [inLocation, redirectTo, startRendering, user]);

  return {
    canRender
  };
};

export default useAppGuard;
