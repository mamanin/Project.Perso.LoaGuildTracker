import useRosterHandler from "../../stores/handlers/rosterHandler.ts";
import { useCallback, useMemo } from "react";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import { snackbarError, snackbarSuccess } from "../../utils/snackbarUtil.ts";
import useActionHandler from "../common/handlerHook.ts";
import { characterService } from "../../services/characterService.ts";
import { validateForm } from "../../utils/validationUtil.ts";
import CharacterFormModel, { updateCharacterFormModelValidatorOptions } from "../../models/roster/CharacterFormModel.ts";

const useUpdateCharacter = () => {
  const { updateCharacter } = useRosterHandler();

  const validate = useCallback(
    (character: CharacterFormModel) => validateForm(updateCharacterFormModelValidatorOptions(character)),
    []
  );

  const handlers = useMemo(() => ({
    condition: (id: string, character: CharacterFormModel) => !!id && validate(character).isValid,
    onFulfilled: (result: CharacterModel) => {
      updateCharacter(result);
      snackbarSuccess(`${result.name} updated successfully.`);
    },
    onRejected: ( _: string, character: CharacterFormModel) =>
      snackbarError(`Unable to update character ${character.name}.`)
  }), [updateCharacter, validate]);

  const { isLoading, execute } = useActionHandler(
    characterService.updateCharacter,
    handlers,
    false
  );

  return {
    isLoading,
    update: execute,
    validate
  }
}

export default useUpdateCharacter;
