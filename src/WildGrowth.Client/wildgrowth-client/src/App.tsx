import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import { appRoutes, authRoutes } from './core/routes';
import AuthLayout from './components/common/AuthLayout.tsx';
import routesConfig from "./core/configs/routesConfig.ts";
import useAxios from "./core/hooks/common/axiosHook.ts";
import useAppGuard from "./core/hooks/common/appGuardHook.ts";
import ConfigurationProvider from "./components/common/ConfigurationProvider.tsx";

function App() {
  const { canRender } = useAppGuard();
  useAxios();

  return canRender && (
    <ConfigurationProvider>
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
    </ConfigurationProvider>
  );
}

export default App;
