import GuildOptionsModel from "@/core/models/guild/GuildOptionsModel.ts";
import { setGuildIdState, setGuildOptionsState } from "@/core/stores/features/guildStateSlice.ts";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler.ts";
import { RootState } from "@/core/stores/store.ts";
import { useDispatch, useSelector } from "react-redux";

const useGuildHandler = () => {
  const { clearGuildTracker } = useTrackerHandler();
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);
  const dispatch = useDispatch();

  const currentGuild = guildOptions?.find(g => g.value === guildId);

  const selectGuild = (guildId: string) => {
    clearGuildTracker();
    dispatch(setGuildIdState(guildId));
  };

  const registerGuild = (guild: GuildOptionsModel) => {
    dispatch(setGuildOptionsState([...guildOptions ?? [], guild]));
    selectGuild(guild.value);
  };

  return {
    currentGuild,
    selectGuild,
    registerGuild
  };
};

export default useGuildHandler;
