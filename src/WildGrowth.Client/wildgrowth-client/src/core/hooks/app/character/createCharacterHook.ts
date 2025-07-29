import CharacterFormModel, { createCharacterFormModelValidatorOptions } from "@/core/models/roster/CharacterFormModel";
import { characterService } from "@/core/services/characterService";
import useRosterHandler from "@/core/stores/handlers/rosterHandler";
import { snackbarError, snackbarSuccess } from "@/core/utils/snackbarUtil.ts";
import { validateForm } from "@/core/utils/validationUtil";
import { useMutation } from "@tanstack/react-query";
import { useCallback } from "react";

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
