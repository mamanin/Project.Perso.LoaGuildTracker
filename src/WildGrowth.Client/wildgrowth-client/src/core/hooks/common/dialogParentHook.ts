import type React from 'react';
import { useRef } from 'react';
import type DialogRef from '@/core/models/common/DialogRef.ts';

const useDialogParent = <TRef extends DialogRef>() => {
  const dialogRef = useRef<TRef>(null);

  const handleDialog = (e: React.MouseEvent<HTMLElement>) => {
    if (!dialogRef.current) return;

    e.stopPropagation();
    dialogRef.current.openDialog();
  };

  return {
    dialogRef,
    handleDialog,
  };
};

export default useDialogParent;
