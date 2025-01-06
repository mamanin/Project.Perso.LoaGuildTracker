import { RouteType } from '../config.ts';
import LoginPage from '../../../views/auth/LoginPage.tsx';
import routesNamesConfig from "../../configs/routesNamesConfig.ts";

const AuthRoutes: RouteType[] = [
  {
    index: true,
    path: `/${routesNamesConfig.AUTH.BASE}/${routesNamesConfig.AUTH.LOGIN}`,
    element: <LoginPage/>,
    state: routesNamesConfig.AUTH.LOGIN
  }
];

export default AuthRoutes;
