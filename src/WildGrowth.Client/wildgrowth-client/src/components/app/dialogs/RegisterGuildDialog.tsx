import { ForwardedRef, forwardRef, useImperativeHandle, useState } from 'react';
import BaseDialog from '../../shared/BaseDialog.tsx';
import { Box } from '@mui/material';

export type RegisterGuildDialogRef = {
  openDialog: () => void;
}

type RegisterGuildDialogProps = {
  // props here
}

const RegisterGuildDialog = forwardRef((props : RegisterGuildDialogProps, ref: ForwardedRef<RegisterGuildDialogRef | undefined>) => {
  const [isOpen, setIsOpen] = useState<boolean>(false);

  console.log(props);

  useImperativeHandle(ref, () : RegisterGuildDialogRef => ({
    openDialog,
  }));

  const openDialog = () => {
    setIsOpen(true);
  };

  const resultDialog = () => {
    setIsOpen(false);
  };

  return (
    <BaseDialog
      state={isOpen}
      stateAction={setIsOpen}
      resultAction={resultDialog}
      title={"Title"}
      desc={"yuiuoio"}>
      <Box>
        body
      </Box>
    </BaseDialog>
  );
});

export default RegisterGuildDialog;
