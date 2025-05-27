import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import { guildService } from "../../services/guildService.ts";
import { useMutation } from "@tanstack/react-query";

const useRemoveCharacterFromGuild = () => {
  const { addCharacterToGuild, removeCharacterFromGuild } = useGuildHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: guildService.removeCharacterFromGuild,
    onMutate: (props) =>
      removeCharacterFromGuild(props.characterId),
    onError: (_, props) =>
      addCharacterToGuild(props.characterId)
  });

  return {
    isPending,
    removeCharacterFromGuild: mutate
  };
};

export default useRemoveCharacterFromGuild;
