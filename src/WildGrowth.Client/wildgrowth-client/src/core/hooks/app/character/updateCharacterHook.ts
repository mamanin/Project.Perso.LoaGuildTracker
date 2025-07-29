import CharacterFormModel, { updateCharacterFormModelValidatorOptions } from "@/core/models/roster/CharacterFormModel.ts";
import CharacterModel from "@/core/models/roster/CharacterModel.ts";
import { characterService } from "@/core/services/characterService.ts";
import useRosterHandler from "@/core/stores/handlers/rosterHandler.ts";
import { snackbarError, snackbarSuccess } from "@/core/utils/snackbarUtil.ts";
import { validateForm } from "@/core/utils/validationUtil.ts";
import { useMutation } from "@tanstack/react-query";
import { useCallback } from "react";

const useUpdateCharacter = () => {
  const { updateCharacter } = useRosterHandler();

  const validate = useCallback(
    (character: CharacterFormModel) => validateForm(updateCharacterFormModelValidatorOptions(character)),
    []
  );

  const { isPending, mutate } = useMutation({
    mutationFn: characterService.updateCharacter,
    onSuccess: (result: CharacterModel) => {
      updateCharacter(result);
      snackbarSuccess(`${result.name} updated successfully.`);
    },
    onError: (_, props) =>
      snackbarError(`Unable to update character ${props.character.name}.`)
  });

  return {
    isPending,
    update: mutate,
    validate
  };
};

export default useUpdateCharacter;
