import { type ForwardedRef, useImperativeHandle, useState } from 'react';
import type DialogRef from '@/core/models/common/DialogRef';

const useDialog = (ref: ForwardedRef<DialogRef | undefined>) => {
  const [isOpen, setIsOpen] = useState<boolean>(false);

  useImperativeHandle(
    ref,
    (): DialogRef => ({
      openDialog,
    }),
  );

  const openDialog = () => setIsOpen(true);

  return {
    isOpen,
    setIsOpen,
  };
};

export default useDialog;
