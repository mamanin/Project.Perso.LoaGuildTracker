import { useEffect } from "react";
import { guildService } from "../../services/guildService.ts";
import { ToSelectOptionsModel } from "../../utils/mapperUtil.ts";
import { useQuery } from "@tanstack/react-query";
import {setGuildOptions} from "../../stores/features/guildStateSlice.ts";
import {useDispatch} from "react-redux";

const useFetchGuilds = () => {
  const dispatch = useDispatch();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['guilds'],
    queryFn: guildService.getGuilds
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    dispatch(setGuildOptions(ToSelectOptionsModel(data)));
  }, [data, dispatch, isSuccess]);

  return {
    isLoading
  };
};

export default useFetchGuilds;
