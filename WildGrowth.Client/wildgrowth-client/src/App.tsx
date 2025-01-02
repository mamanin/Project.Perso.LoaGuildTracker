import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import { appRoutes, authRoutes } from './core/routes';
import { useIsAuthenticated, useMsal } from '@azure/msal-react';
import { useDispatch } from 'react-redux';
import { setBosses, setClasses } from './core/stores/features/configStateSlice.ts';
import { configSerivce } from './core/services/configService.ts';
import { rosterService } from './core/services/rosterService.ts';
import { setRosterCharacters } from './core/stores/features/rosterStateSlice.ts';
import { useEffect, useState } from 'react';
import AuthLayout from './components/common/AuthLayout.tsx';
import { AUTH_BASE_PATH } from './core/routes/features/AuthRoutes.tsx';
import { APP_BASE_PATH, APP_MAIN_PATH } from './core/routes/features/AppRoutes.tsx';
import { msalConfig } from './core/auth/msalConfig.ts';
import { InteractionStatus } from '@azure/msal-browser';

function App() {
  const [canRender, setCanRender] = useState<boolean>(false);

  const { accounts, instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const dispatch = useDispatch();

  useEffect(() => {
    if (inProgress !== InteractionStatus.None) {
      console.log('Waiting for authentication...');
      return;
    }

    if (!isAuthenticated) {
      window.location.href.includes('/auth')
        ? renderApp()
        : redirectTo('/auth');

      return;
    }

    window.location.href.includes('app')
      ? initializeApp()
      : redirectTo('/app');

    return () => setCanRender(false);
  }, [inProgress, isAuthenticated, accounts, instance]);

  const redirectTo = (path: string) => {
    console.log(`Redirecting to ${path}...`);
    window.location.href = path;
  };

  const initializeApp = () => {
    console.log('Loading configuration...');

    instance.setActiveAccount(
      accounts.find((u) => u.environment === msalConfig.b2cPolicies.authorityDomain) ?? null);

    loadConfiguration();
  };

  const loadConfiguration = () => {
    dispatch(setClasses(configSerivce.getClasses()));
    dispatch(setBosses(configSerivce.getBosses()));
    dispatch(setRosterCharacters(rosterService.getRosterCharacters()));

    renderApp();
  };

  const renderApp = () => {
    console.log('Ready for rendering...');
    setCanRender(true);
  };

  return canRender && (
    <BrowserRouter>
      <Routes>
        <Route path={AUTH_BASE_PATH} element={<AuthLayout/>}>
          {authRoutes}
        </Route>

        <Route path={APP_BASE_PATH} element={<MainLayout/>}>
          {appRoutes}
        </Route>

        <Route path="*" element={
          <Navigate to={APP_MAIN_PATH} replace/>
        }/>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
