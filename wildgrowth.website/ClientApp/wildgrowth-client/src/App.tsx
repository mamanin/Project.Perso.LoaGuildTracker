import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from "./components/layouts/MainLayout";
import AuthLayout from './components/layouts/AuthLayout.tsx';
import { appRoutes, authRoutes } from './core/routes';
import AuthRouteGuard from './components/layouts/AuthRouteGuard.tsx';
import { Button } from '@mui/material';

function App() {
  const AUTH_ROUTE = '/auth/login';
  const HOME_ROUTE = '/app/tracker';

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
  )
}

export default App
