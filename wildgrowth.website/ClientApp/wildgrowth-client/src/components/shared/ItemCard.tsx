import zIndexConfig from '../../core/configs/zIndexConfig.ts';
import assets from '../../core/assets';
import { useState } from 'react';
import { Box } from '@mui/material';
import ClickHandler from './ClickHandler.tsx';
import * as React from 'react';
import EditIcon from '@mui/icons-material/Edit';

type ItemCardProps = {
  bgImage: string;
  children: (isEditing: boolean) => React.JSX.Element;
}

const ItemCard = (props: ItemCardProps) => {
  const [isEditing, setIsEditing] = useState<boolean>(false);

  const enableEditModeHandler = () => {
    setIsEditing(true);
    setTimeout(() => document.getElementsByTagName('input')[0]?.focus(), 200);
  }

  const outsideClickHandler = () =>
    setIsEditing(false);


  return (
    <>
      <Box
        onClick={() => enableEditModeHandler()}
        className={'flex flex-col justify-end clickable relative w-full px-3 py-2 bg-cover bg-center bg-no-repeat rounded-xl'}
        sx={{
          zIndex: zIndexConfig.itemCard.zIndex,
          aspectRatio: '2/1',
          backgroundImage: `url(${assets.tmp.loa_class})`,
          '& .hidden-child' : {
            visibility: 'hidden'
          },
          '&:hover .hidden-child': {
            visibility: 'visible !important'
          }
        }}>
        <>
          { props.children(isEditing) }
        </>

        {
          !isEditing && (
            <EditIcon
              className="hidden-child absolute right-3 bottom-2"
              fontSize="small" />
          )
        }
      </Box>

      {
        isEditing && (
          <ClickHandler
            zIndex={zIndexConfig.itemCard.outsideClickHandler.zIndex}
            handleClick={outsideClickHandler}/>
        )
      }
    </>
  );
}

export default ItemCard;