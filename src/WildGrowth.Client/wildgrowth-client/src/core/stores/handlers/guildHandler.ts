import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import GuildOptionsModel from "../../models/guild/GuildOptionsModel.ts";
import { setGuildId, setGuildOptions } from "../features/guildStateSlice.ts";
import useTrackerHandler from "./trackerHandler.ts";

const useGuildHandler = () => {
  const { guildOptions } = useSelector((state: RootState) => state.guildState);
  const dispatch = useDispatch();
  const { clearGuildTracker } = useTrackerHandler();

  const selectGuild = (guildId: string | null) => {
    dispatch(setGuildId(guildId));
    clearGuildTracker()
  }

  const registerGuild = (guild: GuildOptionsModel) => {
    dispatch(setGuildOptions([...guildOptions, guild]));
    dispatch(setGuildId(guild.value));
  };

  return {
    selectGuild,
    registerGuild
  };
};

export default useGuildHandler;
