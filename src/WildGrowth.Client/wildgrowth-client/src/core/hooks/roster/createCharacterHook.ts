import useRosterHandler from "../../stores/handlers/rosterHandler.ts";
import useActionHandler from "../common/handlerHook.ts";
import { characterService } from "../../services/characterService.ts";
import { snackbarError, snackbarSuccess } from "../../utils/snackbarUtil.ts";
import { useCallback, useMemo } from "react";
import { validateForm } from "../../utils/validationUtil.ts";
import ActionHandlersModel from "../../models/common/ActionHandlersModel.ts";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import CharacterFormModel, { createCharacterFormModelValidatorOptions } from "../../models/roster/CharacterFormModel.ts";

const useCreateCharacter = (resetForm: () => void) => {
  const { addCharacter } = useRosterHandler();

  const validate = useCallback(
    (character: CharacterFormModel) => validateForm(createCharacterFormModelValidatorOptions(character)),
    []
  );

  const handlers: ActionHandlersModel<[character: CharacterFormModel], CharacterModel> = useMemo(() => ({
    condition: (character: CharacterFormModel) => validate(character).isValid,
    onFulfilled: (result: CharacterModel) => {
      resetForm();
      addCharacter(result);
      snackbarSuccess(`${result.name} created successfully.`);
    },
    onRejected: (character: CharacterFormModel) => 
      snackbarError(`Unable to create character ${character.name}.`)
  }), [addCharacter, resetForm, validate]);
  
  const { isLoading, execute } = useActionHandler(
    characterService.createCharacter,
    handlers,
    false
  );
  
  return {
    isLoading,
    create: execute,
    validate
  }
}

export default useCreateCharacter;
