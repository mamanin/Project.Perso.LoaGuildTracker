import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import useActionHandler from "../common/handlerHook.ts";
import { guildService } from "../../services/guildService.ts";
import { useMemo } from "react";
import ActionHandlersModel from "../../models/common/ActionHandlersModel.ts";

const useRemoveCharacterFromGuild = () => {
  const { addCharacterToGuild, removeCharacterFromGuild } = useGuildHandler();

  const handlers: ActionHandlersModel<[guildId: string, characterId: string], void> = useMemo(() => ({
    onBefore: (_: string, characterId: string) => removeCharacterFromGuild(characterId),
    onRejected: (_: string, characterId: string) => addCharacterToGuild(characterId)
  }), [addCharacterToGuild, removeCharacterFromGuild]);

  const { isLoading, execute } = useActionHandler(
    guildService.removeCharacterFromGuild,
    handlers,
    false
  );

  return {
    isLoading,
    removeCharacterFromGuild: execute
  };
};

export default useRemoveCharacterFromGuild;
