import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import { appRoutes, authRoutes } from './core/routes';
import AuthLayout from './components/common/AuthLayout.tsx';
import routesConfig from "./core/configs/routesConfig.ts";
import useAxios from "./core/hooks/common/axiosHook.ts";
import useAppGuard from "./core/hooks/common/appGuardHook.ts";
import AppRoutes from "./core/routes/features/AppRoutes.tsx";

function App() {
  const { canRender } = useAppGuard();
  useAxios();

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
          <Navigate to={AppRoutes.find(x => x.index)?.path ?? '/'} replace/>
        }/>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
