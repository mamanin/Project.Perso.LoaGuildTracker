import { Typography } from '@mui/material';
import assets from '../../../core/assets';
import EditableTypography from '../../shared/EditableTypography.tsx';
import * as React from 'react';
import ItemCard from '../../shared/ItemCard.tsx';

const CharacterCard = () => {
  const saveChangesHandler = (value: string) =>
    console.log(value);

  return (
    <ItemCard
      bgImage={assets.tmp.loa_class}>
      {(isEditing: boolean) => (
        <>
          <Typography
            variant="h4"
            className={'ellipsis'}>
            Reaper
          </Typography>

          <Typography
            variant="h1"
            className={'ellipsis'}>
            Ekalypso
          </Typography>

          <EditableTypography
            isEditing={isEditing}
            value={"1621"}
            setValueAction={saveChangesHandler}
            placeholder="Ilvl"
            variant="h5"
          />
        </>
      )}
    </ItemCard>
  );
};

export default CharacterCard;