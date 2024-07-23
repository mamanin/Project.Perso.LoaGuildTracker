import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import AuthLayout from './components/common/AuthLayout.tsx';
import { appRoutes, authRoutes } from './core/routes';
import AuthRouteGuard from './components/common/AuthRouteGuard.tsx';
import { AuthenticationResult, EventType } from '@azure/msal-browser';
import { useMsal } from '@azure/msal-react';

function App() {
  const AUTH_ROUTE = '/auth/login';
  const HOME_ROUTE = '/app/tracker';

  const { instance} = useMsal();

  // instance.addEventCallback((event) => {
  //   console.log(event);
  //   if (event.eventType === EventType.LOGIN_SUCCESS && event.payload) {
  //     const payload = event.payload as AuthenticationResult;
  //     const account = payload.account;
  //     instance.setActiveAccount(account);
  //   }
  // });
  //
  // instance
  //   .handleRedirectPromise()
  //   .then((resp) => console.log(resp))
  //   .catch((err) => {
  //     console.error('authentication error : ', err);
  //   });


  return (
    <BrowserRouter>
      <Routes>
        <Route path="/auth" element={
          <AuthRouteGuard
            redirectRoute={HOME_ROUTE}
            routeLayout={<AuthLayout/>}
            publicRoute={true}
          />
        }>
          {authRoutes}
        </Route>

        <Route path="/app" element={
          <AuthRouteGuard
            redirectRoute={AUTH_ROUTE}
            routeLayout={<MainLayout/>}
            publicRoute={false}
          />
        }>
          {appRoutes}
        </Route>

        <Route path="*" element={
          <Navigate to={HOME_ROUTE} replace/>
        }/>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
