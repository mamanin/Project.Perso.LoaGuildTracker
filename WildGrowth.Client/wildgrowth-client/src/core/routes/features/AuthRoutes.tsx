import { RouteType } from '../config.ts';
import LoginPage from '../../../views/auth/LoginPage.tsx';
import routesConfig from "../../configs/routesConfig.ts";
import RegisterPage from "../../../views/auth/RegisterPage.tsx";

const AuthRoutes: RouteType[] = [
  {
    index: true,
    path: `/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.LOGIN}`,
    element: <LoginPage/>,
    state: routesConfig.AUTH.LOGIN
  },
  {
    path: `/${routesConfig.AUTH.BASE}/${routesConfig.AUTH.REGISTER}`,
    element: <RegisterPage/>,
    state: routesConfig.AUTH.REGISTER
  }
];

export default AuthRoutes;
