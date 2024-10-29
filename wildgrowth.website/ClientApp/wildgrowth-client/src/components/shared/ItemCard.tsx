import zIndexConfig from '../../core/configs/zIndexConfig.ts';
import * as React from 'react';
import { useState } from 'react';
import { Box } from '@mui/material';
import ClickHandler from './ClickHandler.tsx';
import EditIcon from '@mui/icons-material/Edit';
import CheckIcon from '@mui/icons-material/Check';
import CloseIcon from '@mui/icons-material/Close';
import ControlPointIcon from '@mui/icons-material/ControlPoint';
import colorConfig from '../../core/configs/colorConfig.ts';
import sizeConfig from '../../core/configs/sizeConfig.ts';

type ItemCardProps = {
  isCreateMode?: boolean;
  bgImage?: string;
  saveChanges: () => void;
  cancelChanges: () => void;
  children: (isEditing: boolean) => React.JSX.Element | undefined;
}

const ItemCard = (props: ItemCardProps) => {
  const [isEditing, setIsEditing] = useState<boolean>(false);

  const enableEditModeHandler = () => {
    setIsEditing(true);
    setTimeout(() => document.getElementById('focus-on-update')
      ?.focus(), 200);
  };

  const disableEditModeHandler = () =>
    setIsEditing(false);

  const saveChangesHandler = () => {
    disableEditModeHandler();
    props.saveChanges();
  };

  const cancelChangesHandler = () => {
    disableEditModeHandler();
    props.cancelChanges();
  };

  return (
    <>
      <Box
        onClick={() => !isEditing ? enableEditModeHandler() : undefined}
        className={'item-card relative px-3 py-2 bg-cover bg-center bg-no-repeat rounded-xl' + (!isEditing ? ' clickable' : '')}
        sx={{
          minHeight: sizeConfig.itemCard.minHeight,
          zIndex: isEditing ? zIndexConfig.itemCard.zIndex : 1,
          aspectRatio: sizeConfig.itemCard.aspectRatio,
          backgroundImage: props.bgImage ? `url(${props.bgImage})` : undefined,
          border: props.isCreateMode ? `0.313rem solid ${colorConfig.app.backgroundColorLighter}` : undefined,
          '& .hidden-child': {
            visibility: 'hidden'
          },
          '&:hover .hidden-child': {
            visibility: 'visible !important'
          }
        }}>
        {
          props.isCreateMode && !props.bgImage && (
            <ControlPointIcon
              className={'absolute top-1/2 left-1/2 -translate-y-1/2 -translate-x-1/2'}
              sx={{
                color: colorConfig.app.backgroundColorLighter,
                fontSize: 55
              }}/>
          )
        }

        {
          props.children(isEditing)
        }

        {
          isEditing ? (
            <Box className="absolute right-3 bottom-2 flex flex-row gap-1">
              <CloseIcon
                className={'clickable svg-shadow'}
                onClick={cancelChangesHandler}/>

              <CheckIcon
                className={'clickable svg-shadow'}
                onClick={saveChangesHandler}/>
            </Box>
          ) : !props.isCreateMode && (
            <EditIcon
              className="hidden-child absolute right-3 bottom-2 svg-shadow"
              fontSize="small"/>
          )
        }
      </Box>

      {
        isEditing && (
          <ClickHandler
            zIndex={zIndexConfig.itemCard.outsideClickHandler.zIndex}
            handleClick={cancelChangesHandler}/>
        )
      }
    </>
  );
};

export default ItemCard;