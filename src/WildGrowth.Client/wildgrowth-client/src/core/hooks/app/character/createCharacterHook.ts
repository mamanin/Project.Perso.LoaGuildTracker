import useRosterHandler from "../../../stores/handlers/rosterHandler.ts";
import { characterService } from "../../../services/characterService.ts";
import { snackbarError, snackbarSuccess } from "../../../utils/snackbarUtil.ts";
import { useCallback } from "react";
import { validateForm } from "../../../utils/validationUtil.ts";
import CharacterFormModel, { createCharacterFormModelValidatorOptions } from "../../../models/roster/CharacterFormModel.ts";
import { useMutation } from "@tanstack/react-query";

const useCreateCharacter = (resetForm: () => void) => {
  const { addCharacter } = useRosterHandler();

  const validate = useCallback(
    (character: CharacterFormModel) => validateForm(createCharacterFormModelValidatorOptions(character)),
    []
  );

  const { isPending, mutate } = useMutation({
    mutationFn: characterService.createCharacter,
    onSuccess: (result) => {
      resetForm();
      addCharacter(result);
      snackbarSuccess(`${result.name} created successfully.`);
    },
    onError: (_, character) =>
      snackbarError(`Unable to create character ${character.name}.`)
  });

  return {
    isPending,
    create: mutate,
    validate
  };
};

export default useCreateCharacter;
