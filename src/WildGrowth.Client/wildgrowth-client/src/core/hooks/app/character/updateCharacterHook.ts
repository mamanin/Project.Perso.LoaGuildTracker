import { useMutation } from '@tanstack/react-query';
import type CharacterFormModel from '@/core/models/roster/CharacterFormModel';
import { characterService } from '@/core/services/characterService';
import useRosterHandler from '@/core/stores/handlers/rosterHandler';
import { snackbarError, snackbarSuccess } from '@/core/utils/snackbarUtil';

const useUpdateCharacter = () => {
  const { updateCharacter } = useRosterHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (character: CharacterFormModel) =>
      characterService.updateCharacter({
        character: character,
        id: character.id as string,
      }),
    onError: (_error, character) => snackbarError(`Unable to update character ${character.name}.`),
    onSuccess: result => {
      updateCharacter(result);
      snackbarSuccess(`${result.name} updated successfully.`);
    },
  });

  return {
    isPending,
    update: mutate,
  };
};

export default useUpdateCharacter;
