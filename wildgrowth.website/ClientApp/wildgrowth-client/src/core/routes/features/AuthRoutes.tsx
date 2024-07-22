import { RouteType } from '../config.ts';
import LoginPage from '../../../views/auth/LoginPage.tsx';

const AuthRoutes: RouteType[] = [
  {
    index: true,
    path: '/auth/login',
    element: <LoginPage/>,
    state: 'login'
  }
];

export default AuthRoutes;
