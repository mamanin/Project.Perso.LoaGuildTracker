import React, { Dispatch, SetStateAction, useEffect } from 'react';
import { Box, Button, Dialog, DialogActions, DialogContent, DialogContentText, DialogTitle, Typography } from '@mui/material';

type BaseDialogProps = {
  state: boolean;
  stateAction: Dispatch<SetStateAction<boolean>>;

  title: string;
  desc?: string;
  resultTxt?: string;
  resultAction?: () => void;
  isDisabled?: boolean;
  hideSecondary?: boolean;

  children: React.JSX.Element;
};

const BaseDialog = (props: BaseDialogProps) => {
  const handleClose = () => {
    props.stateAction(false);
  };

  useEffect(() => {
    console.log(props.children);
  }, []);

  return (
    <Dialog
      open={props.state}
      onClose={handleClose}
      scroll="paper"
      fullWidth>
      <DialogTitle variant="h1" id="scroll-dialog-title" className="flex flex-col gap-2">
        {props.title}
      </DialogTitle>

      <DialogContent className="pb-2">
        <DialogContentText className="mb-1">
          {props.desc}
        </DialogContentText>

        {props.children}
      </DialogContent>

      <DialogActions className="pb-4 px-6">
        {
          !!props.resultAction && (
            <Box className="flex flex-row gap-2">
              {
                !props.hideSecondary ? (
                  <Typography
                    variant="subtitle1"
                    className="clickable"
                    onClick={handleClose}>
                    Annuler
                  </Typography>
                ) : undefined
              }
              <Button
                variant="outlined"
                disabled={props.isDisabled}
                onClick={props.resultAction}>
                {
                  props.resultTxt != undefined
                    ? props.resultTxt
                    : 'Enregistrer'
                }
              </Button>
            </Box>
          )
        }
      </DialogActions>
    </Dialog>
  );
};

export default BaseDialog;
