import GuildSelector from "../app/tracker/GuildSelector.tsx";
import { useEffect, useState } from "react";
import { guildService } from "../../core/services/guildService.ts";
import { useDispatch } from "react-redux";
import routesNamesConfig from "../../core/configs/routesNamesConfig.ts";
import { setGuildOptions } from "../../core/stores/features/trackerStateSlice.ts";
import { ToSelectOptionsModel } from "../../core/utils/mapperUtil.ts";

const NavbarContentManager = () => {
  const dispatch = useDispatch();

  const [isLoading, setIsLoading] = useState<boolean>(false);

  useEffect(() => {
    switch (window.location.pathname) {
      case `/${routesNamesConfig.APP.BASE}/${routesNamesConfig.APP.TRACKER}`:
        loadGuilds();
        break;
      default:
        setIsLoading(false);
    }

    return () => setIsLoading(true);
  }, []);

  const loadGuilds = () => {
    guildService
      .getGuilds()
      .then(guilds => {
        console.log(guilds);
        console.log(ToSelectOptionsModel(guilds));
        dispatch(setGuildOptions(ToSelectOptionsModel(guilds)));
      })
      .finally(() => setIsLoading(false));
  };

  if (isLoading) {
    return <></>;
  }

  switch (window.location.pathname) {
    case `/${routesNamesConfig.APP.BASE}/${routesNamesConfig.APP.TRACKER}`:
      return <GuildSelector/>;
    default:
      return <></>;
  }
};

export default NavbarContentManager;
