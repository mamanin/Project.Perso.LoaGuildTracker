import { Box } from '@mui/material';
import assets from '../../../core/assets';
import EditableTypography from '../../shared/EditableTypography.tsx';
import EditableSelect from '../../shared/EditableSelect.tsx';
import * as React from 'react';
import ItemCard from '../../shared/ItemCard.tsx';
import { useState } from 'react';
import CharacterDetailsModel from '../../../core/models/roster/CharacterDetailsModel.ts';
import { nameof } from 'ts-simple-nameof';
import upsertCharacterOptions from '../../../core/options/upsertCharacterOptions.ts';
import SelectOptions from '../../../core/models/common/SelectOptions.ts';

// TODO : store call to get classes
const classesOptions: Array<SelectOptions<string>> = [
  {
    value: "Reaper",
    label: "ReaperL"
  },
  {
    value: "2",
    label: "2Ldjyskuhqjkdqmosidloksqmldsq"
  },
  {
    value: "3",
    label: "3L"
  }
];

type UpsertCharacterCardProps = {
  characterDetails?: CharacterDetailsModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const options = props.characterDetails
    ? upsertCharacterOptions.updateCharacterOptions
    : upsertCharacterOptions.createCharacterOptions;

  const [characterDetails, setCharacterDetails] = useState<CharacterDetailsModel>(props.characterDetails ?? {
    class: "",
    name: "",
    ilvl: ""
  });

  const handleChange = (name: string, value: any) =>
    setCharacterDetails((prevState) => ({
      ...prevState,
      [name]: value
    }));
  
  const saveChangesHandler = () => {
    console.log(characterDetails);
  }

  const cancelChangesHandler = () =>
    setCharacterDetails (props.characterDetails ?? {
      class: "",
      name: "",
      ilvl: ""
    })

  return (
    <ItemCard
      bgImage={assets.tmp.loa_class}
      saveChanges={saveChangesHandler}
      cancelChanges={cancelChangesHandler}>
      {(isEditing: boolean) => (
        <>
          <EditableSelect<string>
            isEditing={options.isClassEditable && isEditing}
            value={characterDetails.class}
            options={classesOptions}
            setValueAction={v =>
              handleChange(nameof<CharacterDetailsModel>(x => x.class), v)}
            placeholder="Class"
            variant="h4"
          />

          <EditableTypography
            isEditing={options.isNameEditable && isEditing}
            value={characterDetails.name}
            setValueAction={v =>
              handleChange(nameof<CharacterDetailsModel>(x => x.name), v)}
            placeholder="Name"
            variant="h1"
          />

          <Box className={"w-3/5"}>
            <EditableTypography
              isEditing={options.isIlvlEditable && isEditing}
              value={characterDetails.ilvl}
              setValueAction={v =>
                handleChange(nameof<CharacterDetailsModel>(x => x.ilvl), v)}
              placeholder="Ilvl"
              variant="h5"
            />
          </Box>
        </>
      )}
    </ItemCard>
  );
};

export default UpsertCharacterCard;