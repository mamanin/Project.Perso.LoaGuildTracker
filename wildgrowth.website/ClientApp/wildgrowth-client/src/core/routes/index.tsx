import {ReactNode} from "react";
import {Route} from "react-router-dom";
import { RouteType } from './config.ts';
import AppRoutes from './features/AppRoutes.tsx';
import PageWrapper from '../../components/layouts/PageWrapper.tsx';
import AuthRoutes from './features/AuthRoutes.tsx';

const generateRoute = (routes: RouteType[]): ReactNode =>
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
