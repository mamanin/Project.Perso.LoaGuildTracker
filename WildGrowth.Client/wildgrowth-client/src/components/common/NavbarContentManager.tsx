import GuildSelector from "../app/common/GuildSelector.tsx";
import { hasFeature } from "../../core/configs/routesConfig.ts";
import { useEffect, useState } from "react";
import RoutesNamesModel from "../../core/models/common/RoutesNamesModel.ts";

const NavbarContentManager = () => {
  const [route, setRoute] = useState<string[]>([]);

  useEffect(() => {
    setRoute(window.location.pathname.split("/").slice(1).map(x => x.toUpperCase()));
  }, [window.location.pathname]);

  if (hasFeature(route as [keyof RoutesNamesModel, "BASE"], "navbar:guild-selector")) {
    return <GuildSelector/>;
  }

  return <></>;
};

export default NavbarContentManager;
