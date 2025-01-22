import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import { appRoutes, authRoutes } from './core/routes';
import AuthLayout from './components/common/AuthLayout.tsx';
import routesConfig from "./core/configs/routesConfig.ts";
import useAxios from "./core/hooks/axiosHook.ts";
import Loader from "./components/shared/Loader.tsx";
import useAppGuard from "./core/hooks/appGuardHook.ts";
// import usePubSub from "./core/hooks/pubSubHook.ts";

function App() {
  const { canRender } = useAppGuard();

  useAxios();
  // usePubSub();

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
  );
}

export default App;
