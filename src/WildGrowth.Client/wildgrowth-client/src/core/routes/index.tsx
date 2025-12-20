import { createBrowserRouter, Navigate } from 'react-router';
import AuthLayout from '@/components/common/AuthLayout.tsx';
import GlobalLayout from '@/components/common/GlobalLayout.tsx';
import MainLayout from '@/components/common/MainLayout.tsx';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import AppRoutes from '@/core/routes/features/AppRoutes.tsx';
import AuthRoutes from '@/core/routes/features/AuthRoutes.tsx';
import authMiddleware from '@/core/routes/middlewares/authMiddleware.ts';
import msalMiddleware from '@/core/routes/middlewares/msalMiddleware.ts';

const routes = createBrowserRouter([
  {
    Component: GlobalLayout,
    children: [
      { Component: AuthLayout, children: [...AuthRoutes] },
      { Component: MainLayout, children: [...AppRoutes], middleware: [authMiddleware] },
      {
        element: <Navigate replace to={routesConfig.appRoutes['app-guild-tracker'].path} />,
        path: '*',
      },
    ],
    middleware: [msalMiddleware],
  },
  {
    element: <Navigate replace to={routesConfig.appRoutes['app-guild-tracker'].path} />,
    path: '*',
  },
]);

export default routes;
