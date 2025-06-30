import { RouteType } from '../config.ts';
import LoginPage from '../../../views/auth/LoginPage.tsx';
import routesConfig from "../../configs/routesConfig.ts";

const AuthRoutes: RouteType[] = [
  {
    index: true,
    path: `/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.LOGIN}`,
    element: <LoginPage/>,
    state: routesConfig.AUTH.LOGIN
  }
];

export default AuthRoutes;
