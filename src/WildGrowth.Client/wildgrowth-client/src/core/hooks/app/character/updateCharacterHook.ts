import CharacterFormModel from "@/core/models/roster/CharacterFormModel";
import { characterService } from "@/core/services/characterService";
import useRosterHandler from "@/core/stores/handlers/rosterHandler";
import { snackbarError, snackbarSuccess } from "@/core/utils/snackbarUtil";
import { useMutation } from "@tanstack/react-query";

const useUpdateCharacter = () => {
  const { updateCharacter } = useRosterHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (character: CharacterFormModel) =>
      characterService.updateCharacter({
        id: character.id!,
        character: character
      }),
    onSuccess: (result) => {
      updateCharacter(result);
      snackbarSuccess(`${result.name} updated successfully.`);
    },
    onError: (_, character) =>
      snackbarError(`Unable to update character ${character.name}.`)
  });

  return {
    isPending,
    update: mutate
  };
};

export default useUpdateCharacter;
