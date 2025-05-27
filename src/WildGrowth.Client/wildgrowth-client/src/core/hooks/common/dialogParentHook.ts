import { useCallback, useRef } from "react";
import DialogRef from "../../models/common/DialogRef.ts";

const useDialogParent = <T extends DialogRef> () => {
  const dialogRef = useRef<T>();

  const handleDialog = useCallback(() => {
    if (!dialogRef.current) return;

    dialogRef.current.openDialog();
  }, [dialogRef]);

  return {
    dialogRef,
    handleDialog
  };
};

export default useDialogParent;
