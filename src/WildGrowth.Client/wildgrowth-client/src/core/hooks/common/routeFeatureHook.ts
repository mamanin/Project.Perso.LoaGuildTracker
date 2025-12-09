import { useSelector } from 'react-redux';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import type RouteConfigModelSatisfier from '@/core/models/common/RoutesNamesModel.ts';
import type { RootState } from '@/core/stores/store.ts';

const useRouteFeature = () => {
  const { pageView } = useSelector((state: RootState) => state.appState);

  const retrieveFeatures = (conf: RouteConfigModelSatisfier) =>
    conf[pageView as keyof typeof conf].features ?? [];

  const hasFeature = (feature: string) =>
    (
      ({
        [routesConfig.appRoutes.base.path]: () =>
          retrieveFeatures(routesConfig.appRoutes).includes(feature),
        [routesConfig.authRoutes.base.path]: () =>
          retrieveFeatures(routesConfig.authRoutes).includes(feature),
      })[`/${globalThis.location.pathname.split('/')[1].toLowerCase()}`] ?? (() => false)
    )();

  return {
    hasFeature,
  };
};

export default useRouteFeature;
