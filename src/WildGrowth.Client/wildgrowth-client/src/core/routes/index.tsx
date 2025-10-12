import type { ReactNode } from 'react';
import { Route } from 'react-router';
import PageWrapper from '@/components/common/PageWrapper';
import type { RouteModel } from '@/core/models/common/RouteModel.ts';
import AppRoutes from '@/core/routes/features/AppRoutes.tsx';
import AuthRoutes from '@/core/routes/features/AuthRoutes.tsx';

const generateRoute = (routes: RouteModel[]): ReactNode =>
  routes.map(route => (
    <Route
      element={<PageWrapper state={route.state}>{route.element}</PageWrapper>}
      index
      key={route.state}
      path={route.path}
    />
  ));

export const authRoutes: ReactNode = generateRoute(AuthRoutes);
export const appRoutes: ReactNode = generateRoute(AppRoutes);
