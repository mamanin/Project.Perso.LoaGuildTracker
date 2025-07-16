import { useCallback } from "react";
import { useSelector } from "react-redux";
import { RootState } from "../../stores/store.ts";
import { routesConfig } from "../../configs/routesConfig.ts";
import RouteConfigModelSatisfier from "../../models/common/RoutesNamesModel.ts";

const useRouteFeature = () => {
  const { pageView } = useSelector((state: RootState) => state.appState);

  const retrieveFeatures = useCallback(
    (conf: RouteConfigModelSatisfier) => conf[pageView as keyof typeof conf].features ?? [],
    [pageView]
  );

  const hasFeature = useCallback(
    (feature: string) => (({
      [routesConfig.appRoutes.base.path]: () => retrieveFeatures(routesConfig.appRoutes).includes(feature),
      [routesConfig.authRoutes.base.path]: () => retrieveFeatures(routesConfig.authRoutes).includes(feature)
    })[`/${window.location.pathname.split('/')[1].toLowerCase()}`] ?? (() => false))(),
    [retrieveFeatures]
  );

  return {
    hasFeature
  };
};

export default useRouteFeature;
