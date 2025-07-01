import { Dispatch, ReactElement, SetStateAction } from 'react';
import { Box, Button, Dialog, DialogActions, DialogContent, DialogContentText, DialogTitle, Typography } from '@mui/material';
import sizeConfig from "../../core/configs/sizeConfig.ts";

type BaseDialogProps = {
  state: boolean;
  stateAction: Dispatch<SetStateAction<boolean>>;

  title?: string;
  desc?: string;
  width?: string;
  height?: string;

  hideTitle?: boolean;

  isContentScrollable?: boolean;

  isDisabled?: boolean;
  hideActions?: boolean;
  hideSecondary?: boolean;
  resultTxt?: string;
  resultAction?: () => void;

  children: ReactElement;
};

const BaseDialog = (props: BaseDialogProps) => {
  const handleClose = () => {
    props.stateAction(false);
  };

  return (
    <Dialog
      open={props.state}
      onClose={handleClose}
      scroll="paper"
      fullWidth
      sx={{
        '& .MuiPaper-root': {
          minHeight: '300px',
          maxHeight: '500px',
          maxWidth: props.width ? 'none' : sizeConfig.dialogs.width,
          width: props.width ? `${props.width} !important` : undefined,
          height: props.height ? `${props.height} !important` : undefined
        }
      }}>
      {
        props.state && (
          <>
            {
              !props.hideTitle && (
                <DialogTitle
                  variant="h1"
                  className="flex flex-col gap-2">
                  {props.title}
                </DialogTitle>
              )
            }

            <DialogContent
              className={"pb-3 " + (props.isContentScrollable ? 'hidden-auto-scroll ' : 'overflow-hidden h-full')}>
              {
                props.desc && (
                  <DialogContentText className="mb-1">
                    {props.desc}
                  </DialogContentText>
                )
              }

              {props.children}
            </DialogContent>

            {
              !props.hideActions && (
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
                              Cancel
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
                              : 'Save'
                          }
                        </Button>
                      </Box>
                    )
                  }
                </DialogActions>
              )
            }
          </>
        )
      }
    </Dialog>
  );
};

export default BaseDialog;
