import GuildSelector from "../app/guild/GuildSelector.tsx";
import { useEffect, useState } from "react";
import RoutesNamesModel from "../../core/models/common/RoutesNamesModel.ts";
import { getRoutesSatisfierFromPath, hasFeature } from "../../core/utils/routesUtil.ts";
import { useSelector } from "react-redux";
import { RootState } from "../../core/stores/store.ts";

const NavbarContentManager = () => {
  const { route } = useNavbarContentManager();

  if (!route)
    return <></>;

  if (hasFeature(route, "navbar:guild-selector"))
    return <GuildSelector/>;

  return <></>;
};

const useNavbarContentManager = () => {
  const [route, setRoute] = useState<[keyof RoutesNamesModel, keyof RoutesNamesModel[keyof RoutesNamesModel]] | undefined>();
  const { pageView } = useSelector((state: RootState) => state.appState);

  useEffect(() => 
    setRoute(getRoutesSatisfierFromPath(window.location)), 
    [pageView]
  );
  
  return {
    route
  }
}

export default NavbarContentManager;
