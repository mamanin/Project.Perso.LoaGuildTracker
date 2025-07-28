import useRosterHandler from "../../../stores/handlers/rosterHandler.ts";
import { useCallback } from "react";
import CharacterModel from "../../../models/roster/CharacterModel.ts";
import { snackbarError, snackbarSuccess } from "../../../utils/snackbarUtil.ts";
import { characterService } from "../../../services/characterService.ts";
import { validateForm } from "../../../utils/validationUtil.ts";
import CharacterFormModel, { updateCharacterFormModelValidatorOptions } from "../../../models/roster/CharacterFormModel.ts";
import { useMutation } from "@tanstack/react-query";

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
