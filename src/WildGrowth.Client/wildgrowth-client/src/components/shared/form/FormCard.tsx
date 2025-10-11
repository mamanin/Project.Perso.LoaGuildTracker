import CheckIcon from '@mui/icons-material/Check';
import CloseIcon from '@mui/icons-material/Close';
import ControlPointIcon from '@mui/icons-material/ControlPoint';
import EditIcon from '@mui/icons-material/Edit';
import { Box, Button } from '@mui/material';
import { type ReactElement, useState } from 'react';
import {
  type Control,
  type FieldValues,
  Form,
  type FormState,
  type FormSubmitHandler,
} from 'react-hook-form';
import ClickHandler from '@/components/shared/ClickHandler.tsx';
import colorConfig from '@/core/configs/colorConfig.ts';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import zIndexConfig from '@/core/configs/zIndexConfig.ts';

type FormCardProps<TFieldValues extends FieldValues> = {
  cardState: 'create' | 'update';

  control: Control<TFieldValues, void, TFieldValues>;
  formState: FormState<TFieldValues>;
  saveChanges: FormSubmitHandler<TFieldValues>;
  cancelChanges: () => void;

  background?: string;
  children: (isEditing: boolean) => ReactElement | undefined;
};

const FormCard = <TFieldValues extends FieldValues>(props: FormCardProps<TFieldValues>) => {
  const { isEditing, edit, save, cancel } = useItemCard<TFieldValues>(
    props.saveChanges,
    props.cancelChanges,
  );

  return (
    <>
      <Form className='form-card' control={props.control} onSubmit={save}>
        <Box
          className={
            'relative h-full rounded-xl bg-center bg-cover bg-no-repeat px-3 py-2'
            + (!isEditing ? 'clickable' : '')
          }
          onClick={() => (!isEditing ? edit() : undefined)}
          sx={{
            '& .hidden-child': { visibility: 'hidden' },
            '&:hover .hidden-child': { visibility: 'visible !important' },
            aspectRatio: sizeConfig.cards.character.aspectRatio,
            backgroundImage: props.background ? `url(${props.background})` : undefined,
            border:
              props.cardState === 'create' || isEditing
                ? `0.3rem solid ${colorConfig.app.backgroundColorLighter}`
                : undefined,
            minHeight: sizeConfig.cards.character.minHeight,
            zIndex: isEditing ? zIndexConfig.card.zIndex : 1,
          }}>
          {props.cardState === 'create' && !props.background && (
            <ControlPointIcon
              className={'-translate-y-1/2 -translate-x-1/2 absolute top-1/2 left-1/2'}
              sx={{ color: colorConfig.app.backgroundColorLighter, fontSize: 55 }}
            />
          )}

          {props.children(isEditing)}

          {isEditing ? (
            <Box className='absolute right-3 bottom-2 flex flex-row gap-1'>
              <CloseIcon className={'clickable svg-shadow'} onClick={cancel} />

              <Button className='contents' type='submit'>
                <CheckIcon
                  className={`svg-shadow${props.formState.isValid ? 'clickable' : 'disable'}`}
                />
              </Button>
            </Box>
          ) : (
            props.cardState === 'update' && (
              <EditIcon
                className='hidden-child svg-shadow absolute right-3 bottom-2'
                fontSize='small'
              />
            )
          )}
        </Box>
      </Form>

      {isEditing && (
        <ClickHandler handleClick={cancel} zIndex={zIndexConfig.card.outsideClickHandler.zIndex} />
      )}
    </>
  );
};

const useItemCard = <TFieldValues extends FieldValues>(
  saveChanges: FormSubmitHandler<TFieldValues>,
  cancelChanges: () => void,
) => {
  const [isEditing, setIsEditing] = useState<boolean>(false);

  const edit = () => {
    setIsEditing(true);
    setTimeout(() => document.getElementById('focus-on-update')?.focus(), 200);
  };

  const save: FormSubmitHandler<TFieldValues> = payload => {
    setIsEditing(false);
    saveChanges(payload);
  };

  const cancel = () => {
    cancelChanges();
    setIsEditing(false);
  };

  return { cancel, edit, isEditing, save };
};

export default FormCard;
