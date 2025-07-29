import AuthLayout from "@/components/common/AuthLayout.tsx";
import MainLayout from "@/components/common/MainLayout.tsx";
import { routesConfig } from "@/core/configs/routesConfig.ts";
import useAppGuard from "@/core/hooks/common/appGuardHook.ts";
import useAxios from "@/core/hooks/common/axiosHook.ts";
import { appRoutes, authRoutes } from '@/core/routes';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';

function App() {
  const { canRender } = useAppGuard();
  useAxios();

  return canRender && (
    <BrowserRouter>
      <Routes>
        <Route path={routesConfig.authRoutes.base.path} element={<AuthLayout/>}>
          {authRoutes}
        </Route>

        <Route path={routesConfig.appRoutes.base.path} element={<MainLayout/>}>
          {appRoutes}
        </Route>

        <Route path="*" element={
          <Navigate to={routesConfig.appRoutes["guild-tracker"].path} replace/>
        }/>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
