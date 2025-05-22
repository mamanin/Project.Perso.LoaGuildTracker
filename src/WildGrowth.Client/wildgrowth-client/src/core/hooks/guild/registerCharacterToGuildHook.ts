import { guildService } from "../../services/guildService.ts";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import { useMutation } from "@tanstack/react-query";

const useRegisterCharacterToGuild = () => {
  const { addCharacterToGuild, removeCharacterFromGuild } = useGuildHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: guildService.registerCharacterToGuild,
    onMutate: (props) =>
      addCharacterToGuild(props.character.characterId),
    onError: (_, props) =>
      removeCharacterFromGuild(props.character.characterId)
  });

  return {
    isPending,
    registerCharacterToGuild: mutate
  };
};

export default useRegisterCharacterToGuild;
