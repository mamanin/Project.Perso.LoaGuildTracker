import { RouteModel } from '../../models/common/RouteModel.ts';
import LoginPage from '../../../views/auth/LoginPage.tsx';
import { routesConfig } from '../../configs/routesConfig.ts';

const AuthRoutes: RouteModel[] = [
  {
    index: true,
    path: routesConfig.authRoutes["login"].path,
    element: <LoginPage/>,
    state: "login"
  }
];

export default AuthRoutes;
