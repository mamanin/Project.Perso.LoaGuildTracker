import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import { useMemo } from "react";
import DictionaryItemModel from "../../models/common/DictionaryItemModel.ts";
import useActionHandler from "../common/handlerHook.ts";
import { guildService } from "../../services/guildService.ts";
import { ToSelectOptionsModel } from "../../utils/mapperUtil.ts";

const useFetchGuilds = () => {
  const { setGuilds } = useGuildHandler();

  const handlers = useMemo(() => ({
    onFulfilled: (guilds: DictionaryItemModel<string>) =>
      setGuilds(ToSelectOptionsModel(guilds))
  }), [setGuilds]);

  const { isLoading, execute } = useActionHandler(
    guildService.getGuilds,
    handlers
  );

  return {
    isLoading,
    fetchGuilds: execute
  };
};

export default useFetchGuilds;
