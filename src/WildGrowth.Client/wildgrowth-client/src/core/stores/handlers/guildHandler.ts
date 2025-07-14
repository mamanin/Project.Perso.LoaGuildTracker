import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import GuildOptionsModel from "../../models/guild/GuildOptionsModel.ts";
import { setGuildIdState, setGuildOptionsState } from "../features/guildStateSlice.ts";
import useTrackerHandler from "./trackerHandler.ts";
import {useCallback, useMemo} from "react";

const useGuildHandler = () => {
  const { clearGuildTracker } = useTrackerHandler();
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);
  const dispatch = useDispatch();
  
  console.log(guildId)

  const currentGuild = useMemo(
    () => guildOptions.find(g => g.value === guildId),
    [guildId, guildOptions]
  );
  
  const selectGuild = useCallback(
    (guildId: string) => {
      clearGuildTracker();
      dispatch(setGuildIdState(guildId));
    },
    [dispatch, clearGuildTracker]
  );

  const registerGuild = useCallback(
    (guild: GuildOptionsModel) => {
      dispatch(setGuildOptionsState([...guildOptions, guild]));
      selectGuild(guild.value);
    },
    [dispatch, guildOptions, selectGuild]
  );

  return {
    currentGuild,
    selectGuild,
    registerGuild
  };
};

export default useGuildHandler;
