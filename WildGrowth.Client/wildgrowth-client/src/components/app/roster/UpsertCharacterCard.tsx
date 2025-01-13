import { Box } from '@mui/material';
import EditableTypography from '../../shared/EditableTypography.tsx';
import EditableSelect from '../../shared/EditableSelect.tsx';
import { useEffect, useState } from 'react';
import ItemCard from '../../shared/ItemCard.tsx';
import CharacterDisplayModel, { createValidatorOptions, initialCharacterDisplayModel, updateValidatorOptions } from '../../../core/models/roster/CharacterDisplayModel.ts';
import { nameof } from 'ts-simple-nameof';
import { upsertCharacterOptions } from '../../../core/options/upsertCharacterOptions.ts';
import UpsertCharacterOptionsModel from '../../../core/models/roster/UpsertCharacterOptionsModel.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import CustomSvgIcon from '../../shared/CustomSvgIcon.tsx';
import { characterService } from "../../../core/services/characterService.ts";
import { snackbarError, snackbarSuccess } from "../../../core/utils/snackbarUtil.ts";
import { validateForm } from "../../../core/utils/validationUtil.ts";
import useRosterHandler from "../../../core/stores/handlers/rosterHandler.ts";

type UpsertCharacterCardProps = {
  isRegistration?: boolean;
  characterDetails?: CharacterDisplayModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const { addCharacter, updateCharacter } = useRosterHandler();
  const { classes } = useSelector((state: RootState) => state.configState);
  const [optionsDetail, setOptionsDetail] = useState<{
    isRegistration: boolean,
    options: UpsertCharacterOptionsModel
  } | undefined>(undefined);
  const [character, setCharacter] = useState<CharacterDisplayModel>(props.characterDetails ?? initialCharacterDisplayModel);

  useEffect(() => {
    setOptionsDetail({
      isRegistration: props.isRegistration ?? false,
      options: props.isRegistration
        ? upsertCharacterOptions.createCharacterOptions
        : upsertCharacterOptions.updateCharacterOptions
    });
  }, [props.characterDetails]);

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

  const validateChangesHandler = () =>
    validateForm(optionsDetail!.isRegistration
      ? createValidatorOptions(character)
      : updateValidatorOptions(character));

  const saveChangesHandler = () =>
    optionsDetail!.isRegistration
      ? createHandler()
      : updateHandler();

  const createHandler = () =>
    characterService
      .createCharacter(character)
      .then(result => {
        addCharacter(result);
        snackbarSuccess(`${result.name} created successfully.`);
        reset();
      })
      .catch(() =>
        snackbarError(`Unable to create character ${character.name}.`));

  const updateHandler = () =>
    characterService
      .updateCharacter(character.id!, character)
      .then(result => {
        updateCharacter(result);
        snackbarSuccess(`${result.name} updated successfully.`);
      })
      .catch(() =>
        snackbarError(`Unable to update character ${character.name}.`));

  const reset = () => {
    setCharacter(props.characterDetails ?? initialCharacterDisplayModel);
  };

  return optionsDetail && (
    <ItemCard
      isUpdateMode={optionsDetail.isRegistration}
      bgImage={character.image}
      saveChanges={saveChangesHandler}
      isValid={validateChangesHandler}
      cancelChanges={reset}>
      {(isEditing: boolean) => optionsDetail && (
        <Box className={'flex flex-col justify-end h-full'}>
          {
            character.icon && (
              <Box
                sx={{
                  paddingTop: !isEditing ? '0.375rem' : 0
                }}
                className={'flex-1 pl-1.5'}>
                <CustomSvgIcon
                  url={character.icon}/>
              </Box>
            )
          }

          <EditableSelect<string>
            isEditing={optionsDetail.options.isClassEditable && isEditing}
            value={character.classType}
            options={configStateSelector.getClassesOptions({ classes })}
            setValueAction={v =>
              handleChange(nameof<CharacterDisplayModel>(x => x.classType), v)}
            placeholder="Class"
            variant="h4"
          />

          <EditableTypography
            isEditing={optionsDetail.options.isNameEditable && isEditing}
            value={character.name}
            setValueAction={v =>
              handleChange(nameof<CharacterDisplayModel>(x => x.name), v)}
            placeholder="Name"
            isDefaultFocus={optionsDetail.isRegistration}
            variant="h1"
          />

          <Box className={'w-3/5'}>
            <EditableTypography
              isEditing={optionsDetail.options.isiLvlEditable && isEditing}
              value={character.iLvl}
              setValueAction={v =>
                handleChange(nameof<CharacterDisplayModel>(x => x.iLvl), v)}
              placeholder="iLvl"
              isDefaultFocus={!optionsDetail.isRegistration}
              variant="h5"
              type="number"
            />
          </Box>
        </Box>
      )}
    </ItemCard>
  );
};

export default UpsertCharacterCard;
