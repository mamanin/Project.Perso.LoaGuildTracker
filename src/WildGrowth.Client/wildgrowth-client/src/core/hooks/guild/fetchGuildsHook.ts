import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import { useEffect } from "react";
import { guildService } from "../../services/guildService.ts";
import { ToSelectOptionsModel } from "../../utils/mapperUtil.ts";
import { useQuery } from "@tanstack/react-query";

const useFetchGuilds = () => {
  const { setGuilds } = useGuildHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['guilds'],
    queryFn: guildService.getGuilds
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    setGuilds(ToSelectOptionsModel(data));
  }, [data, isSuccess, setGuilds]);

  return {
    isLoading
  };
};

export default useFetchGuilds;
