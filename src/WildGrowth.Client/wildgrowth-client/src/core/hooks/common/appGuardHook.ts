import { routesConfig } from "@/core/configs/routesConfig.ts";
import useFetchUser from "@/core/hooks/app/user/fetchUserHook.ts";
import { RootState } from "@/core/stores/store.ts";
import { InteractionStatus } from "@azure/msal-browser";
import { useAccount, useIsAuthenticated, useMsal } from "@azure/msal-react";
import { useEffect, useState } from "react";
import { useSelector } from "react-redux";

const useAppGuard = () => {
  const { fetch: getUser } = useFetchUser();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();
  const { inProgress } = useMsal();

  const { user } = useSelector((state: RootState) => state.userState);
  const [canRender, setCanRender] = useState<boolean>(false);

  // TODO: remove this shit and fix react router
  const [shouldRedirect, setShouldRedirect] = useState<string | null>(null);
  useEffect(() => {
    if (shouldRedirect) {
      window.location.href = shouldRedirect;
    }
  }, [shouldRedirect]);

  const inLocation = (path: string) =>
    window.location.href.includes(path);

  const redirectTo = (path: string) => {
    console.log(`Redirecting to ${path}...`);
    setShouldRedirect(path);
  };

  const startRendering = () => {
    console.log('Starting app rendering...');
    setCanRender(true);
  };

  useEffect(() => {
    if (inProgress !== InteractionStatus.None) {
      console.log('Waiting for authentication...');
      return;
    }

    if (!isAuthenticated) {
      if (!inLocation(routesConfig.authRoutes.base.path)) {
        redirectTo(routesConfig.authRoutes["login"].path);
        return;
      }

      startRendering();
      return;
    }

    if (!account)
      return;

    if (!inLocation(routesConfig.appRoutes.base.path)) {
      redirectTo(routesConfig.appRoutes["guild-tracker"].path);
      return;
    }

    getUser();
  }, [inProgress, isAuthenticated, account]);

  useEffect(() => {
    if (!user)
      return;

    startRendering();
  }, [user]);

  return {
    canRender
  };
};

export default useAppGuard;
