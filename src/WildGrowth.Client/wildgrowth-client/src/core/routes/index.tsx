import { createBrowserRouter, Navigate } from 'react-router';
import AuthLayout from '@/components/common/AuthLayout.tsx';
import GlobalLayout from '@/components/common/GlobalLayout.tsx';
import MainLayout from '@/components/common/MainLayout.tsx';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import AppRoutes from '@/core/routes/features/AppRoutes.tsx';
import AuthRoutes from '@/core/routes/features/AuthRoutes.tsx';
import AuthMiddleware from '@/core/routes/middlewares/AuthMiddleware.ts';

const routes = createBrowserRouter([
  {
    Component: GlobalLayout,
    children: [
      { Component: AuthLayout, children: [...AuthRoutes], path: '/auth' },
      { Component: MainLayout, children: [...AppRoutes], path: '/app' },
    ],
    middleware: [AuthMiddleware],
    path: '/',
  },
  {
    element: <Navigate replace to={routesConfig.appRoutes['app-guild-tracker'].path} />,
    path: '*',
  },
]);

export default routes;
