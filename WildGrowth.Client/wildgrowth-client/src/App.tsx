import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import { appRoutes, authRoutes } from './core/routes';
import { useAccount, useIsAuthenticated, useMsal } from '@azure/msal-react';
import { useDispatch, useSelector } from 'react-redux';
import { setRaids, setClasses } from './core/stores/features/configStateSlice.ts';
import { configService } from './core/services/configService.ts';
import { useEffect, useState } from 'react';
import AuthLayout from './components/common/AuthLayout.tsx';
import routesConfig from "./core/configs/routesConfig.ts";
import useMsalService from "./core/hooks/msalServiceHook.ts";
import useAxios from "./core/hooks/axiosHook.ts";
import { userService } from "./core/services/userService.ts";
import Loader from "./components/shared/Loader.tsx";
import { setUser } from "./core/stores/features/userStateSlice.ts";
import { InteractionStatus } from "@azure/msal-browser";
import { RootState } from "./core/stores/store.ts";

function App() {
  const dispatch = useDispatch();
  const { acquireToken, initializeAccount } = useMsalService();
  const { accounts, instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const account = useAccount();
  const configureAxios = useAxios();
  const { user } = useSelector((state: RootState) => state.userState);

  const [canRender, setCanRender] = useState<boolean>(false);

  useEffect(() => configureAxios(), []);

  useEffect(() => {
    if (inProgress !== InteractionStatus.None) {
      console.log('Waiting for authentication...');
      return;
    }

    if (!isAuthenticated) {
      inLocation(`/${routesConfig.AUTH.LOGIN}`)
        ? renderApp()
        : redirectTo(`/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.LOGIN}`);
      return;
    }

    initializeAccount();

    return () => setCanRender(false);
  }, [inProgress, isAuthenticated, accounts, instance]);

  useEffect(() => {
    if (!account)
      return;

    acquireToken()
      .then(() => loadConfiguration());
  }, [account]);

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

  const loadConfiguration = () => {
    Promise.all([
      configService.getClasses(),
      configService.getRaids(),
      userService.get()
    ]).then(([classes, raids, user]) => {
      dispatch(setClasses(classes.items));
      dispatch(setRaids(raids.items));
      dispatch(setUser(user));
    }).catch((error) => {
      // TODO: Error page
      console.error(error);
    });
  };

  const renderApp = () => {
    console.log('Ready for rendering...');
    setCanRender(true);
  };

  return !canRender ? (
    <Loader/>
  ) : (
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
  )
}

export default App;
