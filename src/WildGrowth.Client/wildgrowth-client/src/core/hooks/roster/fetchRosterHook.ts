import useRosterHandler from "../../stores/handlers/rosterHandler.ts";
import { characterService } from "../../services/characterService.ts";
import useActionHandler from "../common/handlerHook.ts";

const useFetchRoster = () => {
  const { setCharacters } = useRosterHandler();

  const { isLoading, execute } = useActionHandler(
    characterService.getRosterCharacters,
    setCharacters
  );

  return {
    isLoading,
    fetchRoster: execute
  };
};

export default useFetchRoster;
