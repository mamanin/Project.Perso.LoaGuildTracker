import ClickHandler from "@/components/shared/ClickHandler.tsx";
import colorConfig from '@/core/configs/colorConfig.ts';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import zIndexConfig from '@/core/configs/zIndexConfig.ts';
import CheckIcon from '@mui/icons-material/Check';
import CloseIcon from '@mui/icons-material/Close';
import ControlPointIcon from '@mui/icons-material/ControlPoint';
import EditIcon from '@mui/icons-material/Edit';
import { Box, Button } from '@mui/material';
import { ReactElement, useState } from 'react';
import { Control, FieldValues, Form, FormState, FormSubmitHandler } from "react-hook-form";

type FormCardProps<TFieldValues extends FieldValues> = {
  cardState: "create" | "update"

  control: Control<TFieldValues, void, TFieldValues>
  formState: FormState<TFieldValues>;
  saveChanges: FormSubmitHandler<TFieldValues>;
  cancelChanges: () => void;

  background?: string;
  children: (isEditing: boolean) => ReactElement | undefined;
}

const FormCard = <TFieldValues extends FieldValues, >(props: FormCardProps<TFieldValues>) => {
  const { isEditing, edit, save, cancel } = useItemCard<TFieldValues>(props.saveChanges, props.cancelChanges);

  return (
    <>
      <Form
        className="form-card"
        control={props.control}
        onSubmit={save}>
        <Box
          onClick={() => !isEditing ? edit() : undefined}
          className={
            'relative px-3 py-2 bg-cover bg-center bg-no-repeat rounded-xl h-full'
            + (!isEditing ? ' clickable' : '')
          }
          sx={{
            minHeight: sizeConfig.cards.character.minHeight,
            zIndex: isEditing ? zIndexConfig.card.zIndex : 1,
            aspectRatio: sizeConfig.cards.character.aspectRatio,
            backgroundImage: props.background ? `url(${props.background})` : undefined,
            border: props.cardState === "create" || isEditing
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
            props.cardState === "create" && !props.background && (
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

                <Button
                  type="submit"
                  className="contents">
                  <CheckIcon
                    className={'svg-shadow' + (props.formState.isValid ? ' clickable' : ' disable')}/>
                </Button>
              </Box>
            ) : props.cardState === "update" && (
              <EditIcon
                className="hidden-child absolute right-3 bottom-2 svg-shadow"
                fontSize="small"/>
            )
          }
        </Box>
      </Form>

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

const useItemCard = <TFieldValues extends FieldValues, >(saveChanges: FormSubmitHandler<TFieldValues>, cancelChanges: () => void) => {
  const [isEditing, setIsEditing] = useState<boolean>(false);

  const edit = () => {
    setIsEditing(true);
    setTimeout(
      () => document.getElementById('focus-on-update')?.focus(),
      200
    );
  };

  const save: FormSubmitHandler<TFieldValues> = (payload) => {
    setIsEditing(false);
    saveChanges(payload);
  };

  const cancel = () => {
    cancelChanges();
    setIsEditing(false);
  };

  return {
    isEditing,
    edit,
    save,
    cancel
  };
};

export default FormCard;
