import { Box } from '@mui/material';
import EditableTypography from '../../shared/EditableTypography.tsx';
import EditableSelect from '../../shared/EditableSelect.tsx';
import ItemCard from '../../shared/ItemCard.tsx';
import CharacterDisplayModel from '../../../core/models/roster/CharacterDisplayModel.ts';
import { nameof } from 'ts-simple-nameof';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import CustomSvgIcon from '../../shared/CustomSvgIcon.tsx';
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { useCallback, useEffect, useMemo, useState } from "react";
import UpsertCharacterOptionsModel from "../../../core/models/roster/UpsertCharacterOptionsModel.ts";
import useCreateCharacter from "../../../core/hooks/app/character/createCharacterHook.ts";
import useUpdateCharacter from "../../../core/hooks/app/character/updateCharacterHook.ts";
import { upsertCharacterOptions } from "../../../core/options/upsertCharacterOptions.ts";
import useCharacterFormModel from "../../../core/hooks/app/character/characterFormHook.ts";

type UpsertCharacterCardProps = {
  isCreationCard?: boolean; // TODO: to "" | ""
  characterDetails?: CharacterDisplayModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const {
    characterState, save, validate, reset, optionsDetail, handleChange
  } = useUpsertCharacterCard(props.isCreationCard ?? false, props.characterDetails);

  return optionsDetail && (
    <ItemCard
      isCreationCard={props.isCreationCard}
      bgImage={characterState.image}
      saveChanges={save}
      validation={validate}
      cancelChanges={reset}>
      {(isEditing: boolean) => optionsDetail && (
        <Box className={'flex flex-col justify-end h-full'}>
          {
            characterState.icon && (
              <Box
                sx={{
                  paddingTop: !isEditing ? '0.375rem' : 0
                }}
                className={'flex-1 pl-1.5'}>
                <CustomSvgIcon
                  url={characterState.icon}/>
              </Box>
            )
          }

          <EditableSelect<string>
            isEditing={optionsDetail.isClassEditable && isEditing}
            value={characterState.classType}
            options={configStateSelector.getClassesOptions({ classes })}
            setValueAction={v =>
              handleChange(nameof<CharacterDisplayModel>(x => x.classType), v)}
            placeholder="Class"
            variant="h4"
          />

          <EditableTypography
            isEditing={optionsDetail.isNameEditable && isEditing}
            value={characterState.name}
            setValueAction={v =>
              handleChange(nameof<CharacterDisplayModel>(x => x.name), v)}
            placeholder="Name"
            isDefaultFocus={props.isCreationCard}
            variant="h1"
          />

          <Box className={'w-3/5'}>
            <EditableTypography
              isEditing={optionsDetail.isiLvlEditable && isEditing}
              value={characterState.iLvl}
              setValueAction={v =>
                handleChange(nameof<CharacterDisplayModel>(x => x.iLvl), v)}
              placeholder="iLvl"
              isDefaultFocus={!props.isCreationCard}
              variant="h5"
              type="number"
            />
          </Box>
        </Box>
      )}
    </ItemCard>
  );
};

// TODO: refacto
const useUpsertCharacterCard = (isCreationCard: boolean, currentCharacter?: CharacterDisplayModel) => {
  const [optionsDetail, setOptionsDetail] = useState<UpsertCharacterOptionsModel | undefined>(undefined);

  const { characterState, handleChange, reset } = useCharacterFormModel(currentCharacter);

  const { create, validate: validateCreate } = useCreateCharacter(reset);
  const { update, validate: validateUpdate } = useUpdateCharacter();

  useEffect(
    () => setOptionsDetail(isCreationCard
      ? upsertCharacterOptions.createCharacterOptions
      : upsertCharacterOptions.updateCharacterOptions
    ), [isCreationCard, currentCharacter]);

  const validate = useMemo(
    () => isCreationCard
      ? validateCreate(characterState)
      : validateUpdate(characterState),
    [characterState, isCreationCard, validateCreate, validateUpdate]
  );

  const save = useCallback(
    () => {
      if (!validate.isValid) return undefined;
      if (isCreationCard) return create(characterState);
      return update({
        id: currentCharacter!.id,
        character: characterState
      });
    },
    [characterState, create, currentCharacter, isCreationCard, update, validate]
  );

  return {
    optionsDetail,
    characterState,
    handleChange,
    validate,
    save,
    reset
  };
};

export default UpsertCharacterCard;
