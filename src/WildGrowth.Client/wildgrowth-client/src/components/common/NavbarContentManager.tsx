import useRouteFeature from "../../core/hooks/common/routeFeatureHook.ts";
import GuildSelector from "../app/guild/GuildSelector.tsx";

const NavbarContentManager = () => {
  const { hasFeature } = useRouteFeature();

  if (hasFeature("navbar:guild-selector"))
    return <GuildSelector/>;

  return <></>;
};

export default NavbarContentManager;
