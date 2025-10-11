import { routesConfig } from '@/core/configs/routesConfig';
import type { RouteModel } from '@/core/models/common/RouteModel';
import LoginPage from '@/views/auth/LoginPage';

const AuthRoutes: RouteModel[] = [
  {
    element: <LoginPage />,
    index: true,
    path: routesConfig.authRoutes['login'].path,
    state: 'login',
  },
];

export default AuthRoutes;
