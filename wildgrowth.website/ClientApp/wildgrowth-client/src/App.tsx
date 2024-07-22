import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import AuthLayout from './components/common/AuthLayout.tsx';
import { appRoutes, authRoutes } from './core/routes';
import AuthRouteGuard from './components/common/AuthRouteGuard.tsx';
import snackbarUtil from './core/utils/snackbarUtil.ts';

function App() {
  const AUTH_ROUTE = '/auth/login';
  const HOME_ROUTE = '/app/tracker';

  snackbarUtil.snackbarSuccess('Welcome to the app !');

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
