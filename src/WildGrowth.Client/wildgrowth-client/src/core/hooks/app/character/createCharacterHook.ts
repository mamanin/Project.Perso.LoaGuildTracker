import { useMutation } from '@tanstack/react-query';
import type { UseFormReset } from 'react-hook-form';
import type CharacterFormModel from '@/core/models/roster/CharacterFormModel.ts';
import { characterService } from '@/core/services/characterService.ts';
import useRosterHandler from '@/core/stores/handlers/rosterHandler.ts';
import { snackbarError, snackbarSuccess } from '@/core/utils/snackbarUtil.ts';

const useCreateCharacter = (reset: UseFormReset<CharacterFormModel>) => {
  const { addCharacter } = useRosterHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (character: CharacterFormModel) => characterService.createCharacter(character),
    onError: (_error, character) => snackbarError(`Unable to create character ${character.name}.`),
    onSuccess: result => {
      reset();
      addCharacter(result);
      snackbarSuccess(`${result.name} created successfully.`);
    },
  });

  return {
    create: mutate,
    isPending,
  };
};

export default useCreateCharacter;
