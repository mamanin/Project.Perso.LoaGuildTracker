import { BrowserRouter, Navigate, Route, Routes } from 'react-router';
import AuthLayout from '@/components/common/AuthLayout.tsx';
import MainLayout from '@/components/common/MainLayout.tsx';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import useAppGuard from '@/core/hooks/common/appGuardHook.ts';
import useAxios from '@/core/hooks/common/axiosHook.ts';
import { appRoutes, authRoutes } from '@/core/routes';

function App() {
  const { canRender } = useAppGuard();
  useAxios();

  return (
    canRender && (
      <BrowserRouter>
        <Routes>
          <Route element={<AuthLayout />} path={routesConfig.authRoutes.base.path}>
            {authRoutes}
          </Route>

          <Route element={<MainLayout />} path={routesConfig.appRoutes.base.path}>
            {appRoutes}
          </Route>

          <Route
            element={<Navigate replace to={routesConfig.appRoutes['guild-tracker'].path} />}
            path='*'
          />
        </Routes>
      </BrowserRouter>
    )
  );
}

export default App;
