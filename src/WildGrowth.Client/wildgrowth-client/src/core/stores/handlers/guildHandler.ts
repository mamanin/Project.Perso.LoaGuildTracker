import GuildOptionsModel from "@/core/models/guild/GuildOptionsModel.ts";
import { setGuildIdState, setGuildOptionsState } from "@/core/stores/features/guildStateSlice.ts";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler.ts";
import { RootState } from "@/core/stores/store.ts";
import { useCallback, useMemo } from "react";
import { useDispatch, useSelector } from "react-redux";

const useGuildHandler = () => {
  const { clearGuildTracker } = useTrackerHandler();
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);
  const dispatch = useDispatch();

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
