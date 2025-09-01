import { routesConfig } from "@/core/configs/routesConfig.ts";
import useFetchUser from "@/core/hooks/app/user/fetchUserHook.ts";
import { RootState } from "@/core/stores/store.ts";
import { InteractionStatus } from "@azure/msal-browser";
import { useAccount, useIsAuthenticated, useMsal } from "@azure/msal-react";
import { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import { matchPath, useLocation, useNavigate } from "react-router";

const useAppGuard = () => {
  const { inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();
  const { pathname } = useLocation();
  const navigate = useNavigate();

  const { fetch: getUser } = useFetchUser();
  const { user } = useSelector((state: RootState) => state.userState);
  const [canRender, setCanRender] = useState<boolean>(false);

  const inLocation = (path: string) =>
    matchPath(path, pathname) !== null;

  const redirectTo = (path: string) => {
    console.log(`Redirecting to ${path}...`);
    navigate(path, { replace: true });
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
