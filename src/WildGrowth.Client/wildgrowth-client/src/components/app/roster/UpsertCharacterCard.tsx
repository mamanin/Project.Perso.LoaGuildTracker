import { Box } from '@mui/material';
import EditableTypography from '../../shared/EditableTypography.tsx';
import EditableSelect from '../../shared/EditableSelect.tsx';
import ItemCard from '../../shared/ItemCard.tsx';
import CharacterDisplayModel from '../../../core/models/roster/CharacterDisplayModel.ts';
import { nameof } from 'ts-simple-nameof';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import CustomSvgIcon from '../../shared/CustomSvgIcon.tsx';
import useUpsertCharacter from "../../../core/hooks/roster/upsertCharacterHook.ts";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";

type UpsertCharacterCardProps = {
  isCreate?: boolean;
  characterDetails?: CharacterDisplayModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const { optionsDetail, character, handleChange, save, validate, reset } = 
    useUpsertCharacter(classes, props.isCreate ?? false, props.characterDetails);

  return optionsDetail && (
    <ItemCard
      isUpdateMode={optionsDetail.isUpdate}
      bgImage={character.image}
      saveChanges={save}
      isValid={validate}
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
            isDefaultFocus={optionsDetail.isUpdate}
            variant="h1"
          />

          <Box className={'w-3/5'}>
            <EditableTypography
              isEditing={optionsDetail.options.isiLvlEditable && isEditing}
              value={character.iLvl}
              setValueAction={v =>
                handleChange(nameof<CharacterDisplayModel>(x => x.iLvl), v)}
              placeholder="iLvl"
              isDefaultFocus={!optionsDetail.isUpdate}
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
