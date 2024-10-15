import { Box, createSvgIcon, SvgIconTypeMap } from '@mui/material';
import EditableTypography from '../../shared/EditableTypography.tsx';
import EditableSelect from '../../shared/EditableSelect.tsx';
import * as React from 'react';
import ItemCard from '../../shared/ItemCard.tsx';
import { useEffect, useState } from 'react';
import CharacterDetailsModel from '../../../core/models/roster/CharacterDetailsModel.ts';
import { nameof } from 'ts-simple-nameof';
import upsertCharacterOptions from '../../../core/options/upsertCharacterOptions.ts';
import SelectOptions from '../../../core/models/common/SelectOptions.ts';
import UpsertCharacterOptionsModel from '../../../core/models/roster/UpsertCharacterOptionsModel.ts';
import { svgUtil } from '../../../core/utils/svgUtil.ts';
import { OverridableComponent } from '@mui/material/OverridableComponent';

// TODO : store call to get classes
const classesOptions: Array<SelectOptions<string>> = [
  {
    value: "ReaperClass",
    label: "Reaper"
  },
  {
    value: "GunlancerClass",
    label: "Gunlancer"
  },
  {
    value: "ArtistClass",
    label: "Artist"
  }
];

type UpsertCharacterCardProps = {
  characterDetails?: CharacterDetailsModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const [optionsDetail, setOptionsDetail] = useState<{isUpdate: boolean, options: UpsertCharacterOptionsModel}|undefined>(undefined);
  const [characterDetails, setCharacterDetails] = useState<CharacterDetailsModel>(props.characterDetails ?? {
    class: "",
    name: "",
    ilvl: ""
  });
  const [ClassIcon, setClassIcon] = useState<OverridableComponent<SvgIconTypeMap> & {muiName: string}|undefined>(undefined);

  // TODO : get icon + img from class
  // Implement mock in store
  useEffect(() => {
    svgUtil.getSvgFromUrl('https://maxmaninsto00.blob.core.windows.net/loa-img/reaper.svg')
      .then(svg => setClassIcon(createSvgIcon(svg, 'ReaperClassSvg')));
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
      [name]: value
    }));

  const saveChangesHandler = () => {
    console.log(characterDetails);
  }

  const cancelChangesHandler = () =>
    setCharacterDetails(props.characterDetails ?? {
      class: "",
      name: "",
      ilvl: ""
    })

  return optionsDetail && (
    <ItemCard
      isCreateMode={optionsDetail.isUpdate}
      bgImage={characterDetails.image}
      saveChanges={saveChangesHandler}
      cancelChanges={cancelChangesHandler}>
      {(isEditing: boolean) => optionsDetail && (
        <>
          {
            ClassIcon && (
              <ClassIcon
                color="primary"/>
            )
          }


          <EditableSelect<string>
            isEditing={optionsDetail.options.isClassEditable && isEditing}
            value={characterDetails.class}
            options={classesOptions}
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
              isEditing={optionsDetail.options.isIlvlEditable && isEditing}
              value={characterDetails.ilvl}
              setValueAction={v =>
                handleChange(nameof<CharacterDetailsModel>(x => x.ilvl), v)}
              placeholder="Ilvl"
              isDefaultFocus={!optionsDetail.isUpdate}
              variant="h5"
            />
          </Box>
        </>
      )}
    </ItemCard>
  );
};

export default UpsertCharacterCard;