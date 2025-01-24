import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import GuildOptionsModel from "../../models/guild/GuildOptionsModel.ts";
import { setGuildId, setGuildOptions } from "../features/guildStateSlice.ts";
import useTrackerHandler from "./trackerHandler.ts";

const useGuildHandler = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);
  const dispatch = useDispatch();
  const { clearGuildTracker } = useTrackerHandler();

  const selectGuild = (guildId: string | null) => {
    clearGuildTracker();
    dispatch(setGuildId(guildId));
  }

  const setGuilds = (guilds: GuildOptionsModel[]) => {
    if(!guildId)
      selectGuild(guilds[0]?.value ?? null)

    if (!guilds.some(go => go.value === guildId))
      selectGuild(null);

    dispatch(setGuildOptions(guilds));
  }

  const registerGuild = (guild: GuildOptionsModel) => {
    dispatch(setGuildOptions([...guildOptions, guild]));
    dispatch(setGuildId(guild.value));
  };

  return {
    selectGuild,
    setGuilds,
    registerGuild
  };
};

export default useGuildHandler;
