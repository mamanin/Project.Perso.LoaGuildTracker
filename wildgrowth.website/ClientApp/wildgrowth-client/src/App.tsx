import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import { appRoutes } from './core/routes';
import { InteractionType } from '@azure/msal-browser';
import { MsalAuthenticationTemplate, useIsAuthenticated, useMsal } from '@azure/msal-react';
import msalConfig from './core/auth/msalConfig.ts';

function App() {
  const APP_ROUTE = '/app/tracker';

  const { accounts, instance } = useMsal();
  const isAuthenticated = useIsAuthenticated();

  instance.setActiveAccount(
    accounts.find((u) => u.environment === msalConfig.b2cPolicies.authorityDomain) ?? null);

  console.log(isAuthenticated);
  console.log(accounts);
  console.log(instance.getActiveAccount());

  return (
    <MsalAuthenticationTemplate interactionType={InteractionType.Redirect}>
      <BrowserRouter>
        <Routes>
          <Route path="/app" element={<MainLayout/>}>
            {appRoutes}
          </Route>

          <Route path="*" element={
            <Navigate to={APP_ROUTE} replace/>
          }/>
        </Routes>
      </BrowserRouter>
    </MsalAuthenticationTemplate>
  );
}

export default App;
