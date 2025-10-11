import { useMutation } from '@tanstack/react-query';
import { guildService } from '@/core/services/guildService';

const useRemoveCharacterFromGuild = (onSuccess: () => void) => {
  const { isPending, mutate } = useMutation({
    mutationFn: guildService.removeCharacterFromGuild,
    onError: () => undefined, // TODO: snackbar error
    onSuccess: onSuccess,
  });

  return {
    isPending,
    removeCharacterFromGuild: mutate,
  };
};

export default useRemoveCharacterFromGuild;
