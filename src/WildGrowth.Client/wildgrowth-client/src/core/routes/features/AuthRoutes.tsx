import type { RouteObject } from 'react-router';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import type RouteHandleModel from '@/core/models/common/RouteHandleModel.ts';
import LoginPage from '@/views/auth/LoginPage';

const AuthRoutes: RouteObject[] = [
  {
    element: <LoginPage />,
    handle: { state: 'auth-login' } satisfies RouteHandleModel,
    index: true,
    path: routesConfig.authRoutes['login'].path,
  },
];

export default AuthRoutes;
