import PageWrapper from '@/components/common/PageWrapper';
import { RouteModel } from "@/core/models/common/RouteModel.ts";
import AppRoutes from "@/core/routes/features/AppRoutes.tsx";
import AuthRoutes from "@/core/routes/features/AuthRoutes.tsx";
import { ReactNode } from 'react';
import { Route } from 'react-router-dom';

const generateRoute = (routes: RouteModel[]): ReactNode =>
  routes.map((route, index) => (
    <Route
      index
      path={route.path}
      element={
        <PageWrapper state={route.state}>
          {route.element}
        </PageWrapper>
      }
      key={index}
    />
  ));

export const authRoutes: ReactNode = generateRoute(AuthRoutes);
export const appRoutes: ReactNode = generateRoute(AppRoutes);
