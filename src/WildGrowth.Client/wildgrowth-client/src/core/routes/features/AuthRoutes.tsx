import { RouteType } from '../config.ts';
import LoginPage from '../../../views/auth/LoginPage.tsx';
import { routesConfig } from '../../configs/routesConfig.ts';

const AuthRoutes: RouteType[] = [
  {
    index: true,
    path: routesConfig.authRoutes["login"].path,
    element: <LoginPage/>,
    state: "login"
  }
];

export default AuthRoutes;
