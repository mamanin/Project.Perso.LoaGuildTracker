import { useEffect, useState } from "react";
import RoutesNamesModel from "../../models/common/RoutesNamesModel.ts";
import { useSelector } from "react-redux";
import { RootState } from "../../stores/store.ts";
import { getRoutesSatisfierFromPath } from "../../utils/routesUtil.ts";

const useRouteNameManager = () => {
  const [route, setRoute] = useState<[keyof RoutesNamesModel, keyof RoutesNamesModel[keyof RoutesNamesModel]] | undefined>();
  const { pageView } = useSelector((state: RootState) => state.appState);

  useEffect(
    () => setRoute(getRoutesSatisfierFromPath(window.location)),
    [pageView]
  );

  return {
    route
  };
};

export default useRouteNameManager;
