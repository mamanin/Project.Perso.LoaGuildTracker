import GuildSelector from "../app/common/GuildSelector.tsx";
import { useEffect, useState } from "react";
import RoutesNamesModel from "../../core/models/common/RoutesNamesModel.ts";
import { getRoutesSatisfierFromPath, hasFeature } from "../../core/utils/routesUtil.ts";

const NavbarContentManager = () => {
  const [route, setRoute] = useState<[keyof RoutesNamesModel, keyof RoutesNamesModel[keyof RoutesNamesModel]] | undefined>();

  useEffect(() => {
    setRoute(getRoutesSatisfierFromPath(window.location));
  }, [window.location.pathname]);

  if (!route)
    return <></>;

  if (hasFeature(route, "navbar:guild-selector"))
    return <GuildSelector/>;

  return <></>;
};

export default NavbarContentManager;
