import { Box, Typography } from '@mui/material';
import assets from '../../../core/assets';
import EditableAutoSaveTypography from '../../shared/EditableAutoSaveTypography.tsx';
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

          <EditableAutoSaveTypography
            isEditing={isEditing}
            value={"1621"}
            setValueAction={saveChangesHandler}
            placeholder={"Ilvl"}
            containerClasses={'w-[80%]'}>
            <Typography
              variant="h5"
              className={'ellipsis'}>
              1621
            </Typography>
          </EditableAutoSaveTypography>
        </>
      )}
    </ItemCard>
  );
};

export default CharacterCard;