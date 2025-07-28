import { guildService } from "../../../services/guildService.ts";
import { useMutation } from "@tanstack/react-query";

const useRegisterCharacterToGuild = (onSuccess: () => void) => {
  const { isPending, mutate } = useMutation({
    mutationFn: guildService.registerCharacterToGuild,
    onSuccess: onSuccess,
    onError: () => undefined  // TODO: snackbar error
  });

  return {
    isPending,
    registerCharacterToGuild: mutate
  };
};

export default useRegisterCharacterToGuild;
