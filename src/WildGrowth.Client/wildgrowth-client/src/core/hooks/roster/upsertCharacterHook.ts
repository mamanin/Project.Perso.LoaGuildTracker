import useRosterHandler from "../../stores/handlers/rosterHandler.ts";
import { useEffect, useState } from "react";
import UpsertCharacterOptionsModel from "../../models/roster/UpsertCharacterOptionsModel.ts";
import CharacterDisplayModel, { createValidatorOptions, initialCharacterDisplayModel, updateValidatorOptions } from "../../models/roster/CharacterDisplayModel.ts";
import { upsertCharacterOptions } from "../../options/upsertCharacterOptions.ts";
import { nameof } from "ts-simple-nameof";
import { configStateSelector } from "../../stores/selectors/configStateSelector.ts";
import { validateForm } from "../../utils/validationUtil.ts";
import useActionHandler from "../common/handlerHook.ts";
import { characterService } from "../../services/characterService.ts";
import { snackbarError, snackbarSuccess } from "../../utils/snackbarUtil.ts";
import ClassModel from "../../models/config/ClassModel.ts";

const useUpsertCharacter = (classes: ClassModel[], isCreate: boolean, currentCharacter?: CharacterDisplayModel) => {
  const [optionsDetail, setOptionsDetail] = useState<{
    isUpdate: boolean,
    options: UpsertCharacterOptionsModel
  } | undefined>(undefined);
  
  const [character, setCharacter] = useState<CharacterDisplayModel>(currentCharacter ?? initialCharacterDisplayModel);
  const { addCharacter, updateCharacter } = useRosterHandler();

  const { isLoading: isCreateLoading, execute: createCharacterAction } = useActionHandler(
    () => characterService.createCharacter(character),
    (result) => {
      addCharacter(result);
      snackbarSuccess(`${result.name} created successfully.`);
      reset();
    },
    () => snackbarError(`Unable to create character ${character.name}.`)
  );

  const { isLoading: isUpdateLoading, execute: updateCharacterAction } = useActionHandler(
    () => characterService.updateCharacter(currentCharacter!.id!, character),
    (result) => {
      updateCharacter(result);
      snackbarSuccess(`${result.name} updated successfully.`);
    },
    () => snackbarError(`Unable to update character ${character.name}.`)
  );

  useEffect(() => {
    setOptionsDetail({
      isUpdate: isCreate,
      options: isCreate
        ? upsertCharacterOptions.createCharacterOptions
        : upsertCharacterOptions.updateCharacterOptions
    });
  }, [isCreate, currentCharacter]);

  const handleChange = (name: string, value: any) =>
    setCharacter((prevState) => ({
      ...prevState,
      [name]: value,
      ...(name == nameof<CharacterDisplayModel>(x => x.classType)
        && {
          image: configStateSelector.getClassImage({ classes: classes, classType: value }),
          icon: configStateSelector.getClassIcon({ classes: classes, classType: value })
        })
    }));

  const validate = () =>
    validateForm(optionsDetail!.isUpdate
      ? createValidatorOptions(character)
      : updateValidatorOptions(character));

  const save = () => {
    if (!validate()) return;
    
    optionsDetail!.isUpdate
      ? createCharacterAction()
      : updateCharacterAction();
  };

  const reset = () =>
    setCharacter(currentCharacter ?? initialCharacterDisplayModel);

  return {
    isLoading: isCreateLoading || isUpdateLoading,
    optionsDetail,
    character,
    handleChange,
    validate,
    save,
    reset
  };
};

export default useUpsertCharacter;
