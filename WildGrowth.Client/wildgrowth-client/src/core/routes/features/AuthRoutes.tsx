import { RouteType } from '../config.ts';
import LoginPage from "../../../views/auth/LoginPage.tsx";

export const AUTH_BASE_PATH = '/auth';

const AuthRoutes: RouteType[] = [
  {
    index: true,
    path: AUTH_BASE_PATH,
    element: <LoginPage/>,
    state: 'login'
  }
];

export default AuthRoutes;
