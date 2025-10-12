import {
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  Typography,
} from '@mui/material';
import type { Dispatch, ReactElement, SetStateAction } from 'react';
import sizeConfig from '@/core/configs/sizeConfig.ts';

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
  return (
    <Dialog
      fullWidth
      onClose={() => props.stateAction(false)}
      open={props.state}
      scroll='paper'
      sx={{
        '& .MuiPaper-root': {
          height: props.height ? `${props.height} !important` : undefined,
          maxHeight: '500px',
          maxWidth: props.width ? 'none' : sizeConfig.dialogs.width,
          minHeight: '300px',
          width: props.width ? `${props.width} !important` : undefined,
        },
      }}>
      {props.state && (
        <>
          {!props.hideTitle && (
            <DialogTitle className='flex flex-col gap-2' variant='h1'>
              {props.title}
            </DialogTitle>
          )}

          <DialogContent
            className={`pb-3${props.isContentScrollable ? 'hidden-auto-scroll' : 'h-full overflow-hidden'}`}>
            {props.desc && <DialogContentText className='mb-1'>{props.desc}</DialogContentText>}

            {props.children}
          </DialogContent>

          {!props.hideActions && (
            <DialogActions className='px-6 pb-4'>
              {!!props.resultAction && (
                <Box className='flex flex-row gap-2'>
                  {!props.hideSecondary ? (
                    <Typography
                      className='clickable'
                      onClick={() => props.stateAction(false)}
                      variant='subtitle1'>
                      Cancel
                    </Typography>
                  ) : undefined}
                  <Button
                    disabled={props.isDisabled}
                    onClick={props.resultAction}
                    variant='outlined'>
                    {props.resultTxt !== undefined ? props.resultTxt : 'Save'}
                  </Button>
                </Box>
              )}
            </DialogActions>
          )}
        </>
      )}
    </Dialog>
  );
};

export default BaseDialog;
