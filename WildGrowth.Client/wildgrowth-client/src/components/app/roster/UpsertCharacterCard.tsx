import { Box } from '@mui/material';
import EditableTypography from '../../shared/EditableTypography.tsx';
import EditableSelect from '../../shared/EditableSelect.tsx';
import { useEffect, useState } from 'react';
import ItemCard from '../../shared/ItemCard.tsx';
import CharacterDetailsModel, { createValidatorOptions, initialCharacterDetailsModel, updateValidatorOptions } from '../../../core/models/roster/CharacterDetailsModel.ts';
import { nameof } from 'ts-simple-nameof';
import { upsertCharacterOptions } from '../../../core/options/upsertCharacterOptions.ts';
import UpsertCharacterOptionsModel from '../../../core/models/roster/UpsertCharacterOptionsModel.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import { useDispatch, useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import CustomSvgIcon from '../../shared/CustomSvgIcon.tsx';
import { characterService } from "../../../core/services/characterService.ts";
import { addCharacter, updateCharacter } from '../../../core/stores/features/rosterStateSlice.ts';
import { snackbarError, snackbarSuccess } from "../../../core/utils/snackbarUtil.ts";
import { validateForm } from "../../../core/utils/validationUtil.ts";

type UpsertCharacterCardProps = {
  isRegistration?: boolean;
  characterDetails?: CharacterDetailsModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const { classes } = useSelector((state: RootState) => state.configState);
  const [optionsDetail, setOptionsDetail] = useState<{
    isRegistration: boolean,
    options: UpsertCharacterOptionsModel
  } | undefined>(undefined);
  const [characterDetails, setCharacterDetails] = useState<CharacterDetailsModel>(props.characterDetails ?? initialCharacterDetailsModel);

  const dispatch = useDispatch();

  useEffect(() => {
    setOptionsDetail({
      isRegistration: props.isRegistration ?? false,
      options: props.isRegistration
        ? upsertCharacterOptions.createCharacterOptions
        : upsertCharacterOptions.updateCharacterOptions
    });
  }, [props.characterDetails]);

  const handleChange = (name: string, value: any) =>
    setCharacterDetails((prevState) => ({
      ...prevState,
      [name]: value,
      ...(name == nameof<CharacterDetailsModel>(x => x.classType)
        && {
          image: configStateSelector.getClassImage({ classes: classes, classType: value }),
          icon: configStateSelector.getClassIcon({ classes: classes, classType: value })
        })
    }));

  const validateChangesHandler = () =>
    validateForm(optionsDetail!.isRegistration
      ? createValidatorOptions(characterDetails)
      : updateValidatorOptions(characterDetails));

  const saveChangesHandler = () =>
    optionsDetail!.isRegistration
      ? createHandler()
      : updateHandler();

  const createHandler = () =>
    characterService
      .createCharacter(characterDetails)
      .then(result => {
        dispatch(addCharacter(result));
        snackbarSuccess(`${result.name} created successfully.`);
        reset();
      })
      .catch(() =>
        snackbarError(`Unable to create character ${characterDetails.name}.`));

  const updateHandler = () =>
    characterService
      .updateCharacter(characterDetails.id!, characterDetails)
      .then(result => {
        dispatch(updateCharacter(result));
        snackbarSuccess(`${result.name} updated successfully.`);
      })
      .catch(() =>
        snackbarError(`Unable to update character ${characterDetails.name}.`));

  const reset = () => {
    setCharacterDetails(props.characterDetails ?? initialCharacterDetailsModel);
  };

  return optionsDetail && (
    <ItemCard
      isUpdateMode={optionsDetail.isRegistration}
      bgImage={characterDetails.image}
      saveChanges={saveChangesHandler}
      isValid={validateChangesHandler}
      cancelChanges={reset}>
      {(isEditing: boolean) => optionsDetail && (
        <Box className={'flex flex-col justify-end h-full'}>
          {
            characterDetails.icon && (
              <Box
                sx={{
                  paddingTop: !isEditing ? '0.375rem' : 0
                }}
                className={'flex-1 pl-1.5'}>
                <CustomSvgIcon
                  url={characterDetails.icon}
                  color="white"/>
              </Box>
            )
          }

          <EditableSelect<string>
            isEditing={optionsDetail.options.isClassEditable && isEditing}
            value={characterDetails.classType}
            options={configStateSelector.getClassesOptions({ classes })}
            setValueAction={v =>
              handleChange(nameof<CharacterDetailsModel>(x => x.classType), v)}
            placeholder="Class"
            variant="h4"
          />

          <EditableTypography
            isEditing={optionsDetail.options.isNameEditable && isEditing}
            value={characterDetails.name}
            setValueAction={v =>
              handleChange(nameof<CharacterDetailsModel>(x => x.name), v)}
            placeholder="Name"
            isDefaultFocus={optionsDetail.isRegistration}
            variant="h1"
          />

          <Box className={'w-3/5'}>
            <EditableTypography
              isEditing={optionsDetail.options.isiLvlEditable && isEditing}
              value={characterDetails.iLvl}
              setValueAction={v =>
                handleChange(nameof<CharacterDetailsModel>(x => x.iLvl), v)}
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
