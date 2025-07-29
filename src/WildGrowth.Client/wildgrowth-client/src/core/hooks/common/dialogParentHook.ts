import DialogRef from "@/core/models/common/DialogRef.ts";
import React, { useCallback, useRef } from "react";

const useDialogParent = <T extends DialogRef>() => {
  const dialogRef = useRef<T>(null);

  const handleDialog = useCallback(
    (e: React.MouseEvent<HTMLElement>) => {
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
