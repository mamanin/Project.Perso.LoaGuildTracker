import { guildService } from "../../services/guildService.ts";
import { useMemo } from "react";
import DictionaryItemModel from "../../models/common/DictionaryItemModel.ts";
import useActionHandler from "../common/handlerHook.ts";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";

const useFetchGuildUserCharacters = (
  condition?: (guildId: string) => boolean
) => {
  const { clearCharactersInGuild, setCharactersInGuildFromDictionary } = useGuildHandler();
  
  const handlers = useMemo(() => ({
    condition: condition,
    onBefore: () =>
      clearCharactersInGuild(),
    onFulfilled: (charactersInGuild: DictionaryItemModel<string>) =>
      setCharactersInGuildFromDictionary(charactersInGuild)
  }), [condition, clearCharactersInGuild, setCharactersInGuildFromDictionary]);

  const { isLoading, execute } = useActionHandler(
    guildService.getGuildUserCharacters,
    handlers
  );

  return {
    isLoading,
    fetchCharactersInGuild: execute
  };
};

export default useFetchGuildUserCharacters;
