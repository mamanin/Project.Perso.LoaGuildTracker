import GuildSelector from "../app/guild/GuildSelector.tsx";
import { hasFeature } from "../../core/utils/routesUtil.ts";
import useRouteNameManager from "../../core/hooks/common/routeNameManager.ts";

const NavbarContentManager = () => {
  const { route } = useRouteNameManager();

  if (!route)
    return <></>;

  if (hasFeature(route, "navbar:guild-selector"))
    return <GuildSelector/>;

  if (hasFeature(route, "navbar:user-information"))
    return <>Todo</>;

  return <></>;
};

export default NavbarContentManager;
