import useRosterHandler from "../../stores/handlers/rosterHandler.ts";
import { characterService } from "../../services/characterService.ts";
import useActionHandler from "../common/handlerHook.ts";
import { useMemo } from "react";
import ActionHandlersModel from "../../models/common/ActionHandlersModel.ts";
import CharacterModel from "../../models/roster/CharacterModel.ts";

const useFetchRoster = () => {
  const { setCharacters } = useRosterHandler();

  const handlers: ActionHandlersModel<[], CharacterModel[]> = useMemo(() => ({
    onFulfilled: setCharacters
  }), [setCharacters]);

  const { isLoading, execute } = useActionHandler(
    characterService.getRosterCharacters,
    handlers
  );

  return {
    isLoading,
    fetchRoster: execute
  };
};

export default useFetchRoster;
