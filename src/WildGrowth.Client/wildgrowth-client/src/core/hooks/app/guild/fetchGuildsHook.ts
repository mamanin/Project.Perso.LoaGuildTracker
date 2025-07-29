import { guildService } from "@/core/services/guildService";
import { setGuildOptionsState } from "@/core/stores/features/guildStateSlice";
import { ToSelectOptionsModel } from "@/core/utils/mapperUtil";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";
import { useDispatch } from "react-redux";

const useFetchGuilds = () => {
  const dispatch = useDispatch();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['guilds'],
    queryFn: guildService.getGuilds
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    dispatch(setGuildOptionsState(ToSelectOptionsModel(data)));
  }, [data, dispatch, isSuccess]);

  return {
    isLoading
  };
};

export default useFetchGuilds;
