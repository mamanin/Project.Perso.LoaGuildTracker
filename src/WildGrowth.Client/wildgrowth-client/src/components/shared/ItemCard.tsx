import ClickHandler from "@/components/shared/ClickHandler.tsx";
import colorConfig from '@/core/configs/colorConfig.ts';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import zIndexConfig from '@/core/configs/zIndexConfig.ts';
import ValidationResultModel from "@/core/models/common/ValidationResultModel.ts";
import CheckIcon from '@mui/icons-material/Check';
import CloseIcon from '@mui/icons-material/Close';
import ControlPointIcon from '@mui/icons-material/ControlPoint';
import EditIcon from '@mui/icons-material/Edit';
import { Box } from '@mui/material';
import { ReactElement, useState } from 'react';

type ItemCardProps = {
  isCreationCard?: boolean; // TODO: "" | ""
  bgImage?: string;
  saveChanges: () => void;
  validation: ValidationResultModel;
  cancelChanges: () => void;
  children: (isEditing: boolean) => ReactElement | undefined;
}

const ItemCard = (props: ItemCardProps) => {
  const { isEditing, edit, save, cancel } = useItemCard(props.saveChanges, props.cancelChanges);

  return (
    <>
      <Box
        onClick={() => !isEditing ? edit() : undefined}
        className={
          'item-card relative px-3 py-2 bg-cover bg-center bg-no-repeat rounded-xl'
          + (!isEditing ? ' clickable' : '')
        }
        sx={{
          minHeight: sizeConfig.cards.character.minHeight,
          zIndex: isEditing ? zIndexConfig.card.zIndex : 1,
          aspectRatio: sizeConfig.cards.character.aspectRatio,
          backgroundImage: props.bgImage ? `url(${props.bgImage})` : undefined,
          border: props.isCreationCard || isEditing
            ? `0.3rem solid ${colorConfig.app.backgroundColorLighter}`
            : undefined,
          '& .hidden-child': {
            visibility: 'hidden'
          },
          '&:hover .hidden-child': {
            visibility: 'visible !important'
          }
        }}>
        {
          props.isCreationCard && !props.bgImage && (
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
                onClick={cancel}/>

              <CheckIcon
                className={'svg-shadow' + (props.validation.isValid ? ' clickable' : ' disable')}
                onClick={save}/>
            </Box>
          ) : !props.isCreationCard && (
            <EditIcon
              className="hidden-child absolute right-3 bottom-2 svg-shadow"
              fontSize="small"/>
          )
        }
      </Box>

      {
        isEditing && (
          <ClickHandler
            zIndex={zIndexConfig.card.outsideClickHandler.zIndex}
            handleClick={cancel}/>
        )
      }
    </>
  );
};

// TODO: callback work
const useItemCard = (saveChanges: () => void, cancelChanges: () => void) => {
  const [isEditing, setIsEditing] = useState<boolean>(false);

  const edit = () => {
    setIsEditing(true);
    setTimeout(
      () => document.getElementById('focus-on-update')?.focus(),
      200
    );
  };

  const disableEditModeHandler = () =>
    setIsEditing(false);

  const save = () => {
    saveChanges();
    disableEditModeHandler();
  };

  const cancel = () => {
    cancelChanges();
    disableEditModeHandler();
  };

  return {
    isEditing,
    edit,
    save,
    cancel
  };
};

export default ItemCard;
