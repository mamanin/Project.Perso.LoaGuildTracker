import { useMutation } from '@tanstack/react-query';
import { guildService } from '@/core/services/guildService.ts';

const useRegisterCharacterToGuild = (onSuccess: () => void) => {
  const { isPending, mutate } = useMutation({
    mutationFn: guildService.registerCharacterToGuild,
    onError: () => undefined, // TODO: snackbar error
    onSuccess: onSuccess,
  });

  return {
    isPending,
    registerCharacterToGuild: mutate,
  };
};

export default useRegisterCharacterToGuild;
