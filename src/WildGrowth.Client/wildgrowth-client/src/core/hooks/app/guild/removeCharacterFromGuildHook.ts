import { guildService } from "../../../services/guildService.ts";
import { useMutation } from "@tanstack/react-query";

const useRemoveCharacterFromGuild = (onSuccess: () => void) => {
  const { isPending, mutate } = useMutation({
    mutationFn: guildService.removeCharacterFromGuild,
    onSuccess: onSuccess,
    onError: () => undefined  // TODO: snackbar error
  });

  return {
    isPending,
    removeCharacterFromGuild: mutate
  };
};

export default useRemoveCharacterFromGuild;
