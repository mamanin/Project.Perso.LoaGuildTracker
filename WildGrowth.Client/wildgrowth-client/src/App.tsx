import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import { appRoutes, authRoutes } from './core/routes';
import { useAccount, useIsAuthenticated, useMsal } from '@azure/msal-react';
import { useDispatch } from 'react-redux';
import { setBosses, setClasses } from './core/stores/features/configStateSlice.ts';
import { configService } from './core/services/configService.ts';
import { useEffect, useState } from 'react';
import AuthLayout from './components/common/AuthLayout.tsx';
import { InteractionStatus } from '@azure/msal-browser';
import routesConfig from "./core/configs/routesConfig.ts";
import useMsalService from "./core/hooks/msalServiceHook.ts";
import useAxios from "./core/hooks/axiosHook.ts";

function App() {
  const dispatch = useDispatch();
  const { acquireToken, initializeAccount } = useMsalService();
  const { accounts, instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();
  const configureAxios = useAxios();

  const [canRender, setCanRender] = useState<boolean>(false);

  useEffect(() => {
    configureAxios();
  }, []);

  useEffect(() => {
    if (inProgress !== InteractionStatus.None) {
      console.log('Waiting for authentication...');
      return;
    }

    if (!isAuthenticated) {
      window.location.href.includes(`/${routesConfig.AUTH.LOGIN}`)
        ? renderApp()
        : redirectTo(`/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.LOGIN}`);
      return;
    }

    window.location.href.includes(`/${routesConfig.APP.BASE}`)
      ? initializeAccount()
      : redirectTo(`/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`);

    return () => {
      setCanRender(false);
    };
  }, [inProgress, isAuthenticated, accounts, instance]);

  useEffect(() => {
    if (!account || !instance)
      return;

    acquireToken()
      .then(() => loadConfiguration());
  }, [account]);

  const redirectTo = (path: string) => {
    console.log(`Redirecting to ${path}...`);
    window.location.href = path;
  };

  const loadConfiguration = () => {
    // TODO: Add global loader

    Promise.all([
      configService.getClasses(),
      configService.getBosses()
    ]).then(([classes, raids]) => {
      dispatch(setClasses(classes.items));
      dispatch(setBosses(raids.items));

      renderApp();
    }).catch((error) => {
      // TODO: Error page
      console.error(error);
    });
  };

  const renderApp = () => {
    console.log('Ready for rendering...');
    setCanRender(true);
  };

  return canRender && (
    <BrowserRouter>
      <Routes>
        <Route path={`/${routesConfig.AUTH.BASE}`} element={<AuthLayout/>}>
          {authRoutes}
        </Route>

        <Route path={`/${routesConfig.APP.BASE}`} element={<MainLayout/>}>
          {appRoutes}
        </Route>

        <Route path="*" element={
          <Navigate to={`/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`} replace/>
        }/>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
