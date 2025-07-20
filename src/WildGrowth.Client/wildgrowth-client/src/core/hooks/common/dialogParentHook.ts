import React, { useCallback, useRef } from "react";
import DialogRef from "../../models/common/DialogRef.ts";

const useDialogParent = <T extends DialogRef>() => {
  const dialogRef = useRef<T>(null);

  const handleDialog = useCallback(
    (e: React.MouseEvent<HTMLElement, MouseEvent>) => {
      if (!dialogRef.current)
        return;

      e.stopPropagation();
      dialogRef.current.openDialog();
    },
    [dialogRef]
  );

  return {
    dialogRef,
    handleDialog
  };
};

export default useDialogParent;
