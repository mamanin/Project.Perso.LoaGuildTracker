import { InteractionStatus } from '@azure/msal-browser';
import { useAccount, useIsAuthenticated, useMsal } from '@azure/msal-react';
import { useEffect, useEffectEvent, useState } from 'react';
import { useSelector } from 'react-redux';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import useFetchUser from '@/core/hooks/app/user/fetchUserHook.ts';
import type { RootState } from '@/core/stores/store.ts';

const useAppGuard = () => {
  const { inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();

  const { fetch: getUser } = useFetchUser();
  const { user } = useSelector((state: RootState) => state.userState);
  const [canRender, setCanRender] = useState<boolean>(false);
  const [redirectPath, setRedirectPath] = useState<string | undefined>(undefined);

  const inLocation = useEffectEvent((path: string) => globalThis.location.href.includes(path));

  const startRendering = useEffectEvent(() => {
    console.log('Starting app rendering...');
    setCanRender(true);
  });

  useEffect(() => {
    if (!redirectPath) return;

    globalThis.location.href = redirectPath;
  }, [
    redirectPath,
  ]);

  useEffect(() => {
    if (inProgress !== InteractionStatus.None) {
      console.log('Waiting for authentication...');
      return;
    }

    if (!isAuthenticated) {
      if (!inLocation(routesConfig.authRoutes.base.path)) {
        setRedirectPath(routesConfig.authRoutes['login'].path);
        return;
      }

      startRendering();
      return;
    }

    if (!account) return;

    if (!inLocation(routesConfig.appRoutes.base.path)) {
      setRedirectPath(routesConfig.appRoutes['app-guild-tracker'].path);
      return;
    }

    getUser();
  }, [
    inProgress,
    isAuthenticated,
    account,
    getUser,
  ]);

  useEffect(() => {
    if (!user) return;

    startRendering();
  }, [
    user,
  ]);

  return {
    canRender,
  };
};

export default useAppGuard;
