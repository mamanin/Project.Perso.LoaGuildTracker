import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import GuildOptionsModel from "../../models/guild/GuildOptionsModel.ts";
import { setCharactersInGuild, setGuildId, setGuildOptions } from "../features/guildStateSlice.ts";
import useTrackerHandler from "./trackerHandler.ts";
import { useCallback } from "react";
import DictionaryItemModel from "../../models/common/DictionaryItemModel.ts";

const useGuildHandler = () => {
  const { guildId, guildOptions, charactersInGuild } = useSelector((state: RootState) => state.guildState);
  const dispatch = useDispatch();
  const { clearGuildTracker } = useTrackerHandler();

  const selectGuild = useCallback((guildId: string | null) => {
    clearGuildTracker();
    dispatch(setGuildId(guildId));
  }, [dispatch, clearGuildTracker]);

  const setGuilds = useCallback((guilds: GuildOptionsModel[]) => {
    if(!guildId)
      selectGuild(guilds[0]?.value ?? null)

    if (!guilds.some(go => go.value === guildId))
      selectGuild(null);

    dispatch(setGuildOptions(guilds));
  }, [dispatch, guildId, selectGuild]);

  const registerGuild = useCallback((guild: GuildOptionsModel) => {
    dispatch(setGuildOptions([...guildOptions, guild]));
    dispatch(setGuildId(guild.value));
  }, [dispatch, guildOptions]);
  
  const clearCharactersInGuild = useCallback(() => {
    dispatch(setCharactersInGuild([]));
  }, [dispatch]);
  
  const setCharactersInGuildFromDictionary = useCallback((charactersInGuild: DictionaryItemModel<string>) => {
    dispatch(setCharactersInGuild(Object.entries(charactersInGuild).map(([key]) => (key))));
  }, [dispatch]);

  const addCharacterToGuild = useCallback((characterState: string) => {
    dispatch(setCharactersInGuild([...charactersInGuild, characterState]));
  }, [dispatch, charactersInGuild]);

  const removeCharacterFromGuild = useCallback((characterId: string) => {
    dispatch(setCharactersInGuild(charactersInGuild.filter(x => x !== characterId)));
  }, [dispatch, charactersInGuild]);

  return {
    selectGuild,
    setGuilds,
    registerGuild,

    clearCharactersInGuild,
    setCharactersInGuildFromDictionary,
    addCharacterToGuild,
    removeCharacterFromGuild
  };
};

export default useGuildHandler;
