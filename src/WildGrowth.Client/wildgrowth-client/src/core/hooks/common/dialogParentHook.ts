import DialogRef from "@/core/models/common/DialogRef.ts";
import React, { useRef } from "react";

const useDialogParent = <TRef extends DialogRef>() => {
  const dialogRef = useRef<TRef>(null);

  const handleDialog = (e: React.MouseEvent<HTMLElement>) => {
    if (!dialogRef.current)
      return;

    e.stopPropagation();
    dialogRef.current.openDialog();
  };

  return {
    dialogRef,
    handleDialog
  };
};

export default useDialogParent;
