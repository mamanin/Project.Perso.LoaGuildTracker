import useActionHandler from "../common/handlerHook.ts";
import { guildService } from "../../services/guildService.ts";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import CharacterIdModel from "../../models/roster/CharacterIdModel.ts";
import { useMemo } from "react";
import ActionHandlersModel from "../../models/common/ActionHandlersModel.ts";
import GuildDetailsModel from "../../models/guild/GuildDetailsModel.ts";

const useRegisterCharacterToGuild = () => {
  const { addCharacterToGuild, removeCharacterFromGuild } = useGuildHandler();

  const handlers: ActionHandlersModel<[guildId: string, characterId: CharacterIdModel], GuildDetailsModel> = useMemo(() => ({
    onBefore: (_: string, characterId: CharacterIdModel) => addCharacterToGuild(characterId.characterId),
    onRejected: (characterId: string) => removeCharacterFromGuild(characterId),
  }), [addCharacterToGuild, removeCharacterFromGuild]);

  const { isLoading, execute } = useActionHandler(
    guildService.registerCharacterToGuild,
    handlers,
    false
  );

  return {
    isLoading,
    registerCharacterToGuild: execute
  };
};

export default useRegisterCharacterToGuild;
