import { Box, createSvgIcon, SvgIconTypeMap } from '@mui/material';
import EditableTypography from '../../shared/EditableTypography.tsx';
import EditableSelect from '../../shared/EditableSelect.tsx';
import * as React from 'react';
import ItemCard from '../../shared/ItemCard.tsx';
import { useEffect, useState } from 'react';
import CharacterDetailsModel, {
  initialCharacterDetailsModel
} from '../../../core/models/roster/CharacterDetailsModel.ts';
import { nameof } from 'ts-simple-nameof';
import { upsertCharacterOptions } from '../../../core/options/upsertCharacterOptions.ts';
import UpsertCharacterOptionsModel from '../../../core/models/roster/UpsertCharacterOptionsModel.ts';
import { svgUtil } from '../../../core/utils/svgUtil.ts';
import { OverridableComponent } from '@mui/material/OverridableComponent';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';

type UpsertCharacterCardProps = {
  characterDetails?: CharacterDetailsModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const [optionsDetail, setOptionsDetail] = useState<{isUpdate: boolean, options: UpsertCharacterOptionsModel}|undefined>(undefined);
  const [characterDetails, setCharacterDetails] = useState<CharacterDetailsModel>(props.characterDetails ?? initialCharacterDetailsModel);
  const [ClassIcon, setClassIcon] = useState<OverridableComponent<SvgIconTypeMap> & {muiName: string}|undefined>(undefined);

  useEffect(() => {
    if (!characterDetails.class)
      return;

    svgUtil.getSvgFromUrl(characterDetails.icon!)
      .then(svg => setClassIcon(createSvgIcon(svg, 'ClassSvg')));
  }, [characterDetails]);

  useEffect(() => {
    setOptionsDetail({
      isUpdate: !(props.characterDetails),
      options: props.characterDetails
        ? upsertCharacterOptions.updateCharacterOptions
        : upsertCharacterOptions.createCharacterOptions
    });
  }, [props.characterDetails]);

  const handleChange = (name: string, value: any) =>
    setCharacterDetails((prevState) => ({
      ...prevState,
      [name]: value,
      ...(name == nameof<CharacterDetailsModel>(x => x.class)
        && {
          image: configStateSelector.getClassDetails({ classes: classes, className: value })!.imageUrl,
          icon: configStateSelector.getClassDetails({ classes: classes, className: value })!.iconUrl
        })
    }));

  const saveChangesHandler = () => {
    console.log(characterDetails);
  }

  const cancelChangesHandler = () => {
    if (!props.characterDetails)
      setClassIcon(undefined);
    setCharacterDetails(props.characterDetails ?? initialCharacterDetailsModel);
  }

  return optionsDetail && (
    <ItemCard
      isCreateMode={optionsDetail.isUpdate}
      bgImage={characterDetails.image}
      saveChanges={saveChangesHandler}
      cancelChanges={cancelChangesHandler}>
      {(isEditing: boolean) => optionsDetail && (
        <Box className={"flex flex-col justify-end h-full"}>
          {
            ClassIcon && (
              <Box
                sx={{
                  paddingTop: !isEditing ? "0.375rem" : 0
                }}
                className={"flex-1 pl-1.5"}>
                <ClassIcon
                  color="primary"/>
              </Box>
            )
          }

          <EditableSelect<string>
            isEditing={optionsDetail.options.isClassEditable && isEditing}
            value={characterDetails.class}
            options={configStateSelector.getClassesOptions({ classes })}
            setValueAction={v =>
              handleChange(nameof<CharacterDetailsModel>(x => x.class), v)}
            placeholder="Class"
            variant="h4"
          />

          <EditableTypography
            isEditing={optionsDetail.options.isNameEditable && isEditing}
            value={characterDetails.name}
            setValueAction={v =>
              handleChange(nameof<CharacterDetailsModel>(x => x.name), v)}
            placeholder="Name"
            isDefaultFocus={optionsDetail.isUpdate}
            variant="h1"
          />

          <Box className={"w-3/5"}>
            <EditableTypography
              isEditing={optionsDetail.options.isiLvlEditable && isEditing}
              value={characterDetails.iLvl}
              setValueAction={v =>
                handleChange(nameof<CharacterDetailsModel>(x => x.iLvl), v)}
              placeholder="iLvl"
              isDefaultFocus={!optionsDetail.isUpdate}
              variant="h5"
            />
          </Box>
        </Box>
      )}
    </ItemCard>
  );
};

export default UpsertCharacterCard;