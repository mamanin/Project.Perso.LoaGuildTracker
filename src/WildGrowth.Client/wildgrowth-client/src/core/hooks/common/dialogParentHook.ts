import { useCallback, useRef } from "react";
import GuildDialogRef from "../../models/common/GuildDialogRef.ts";

const useDialogParent = () => {
  const dialogRef = useRef<GuildDialogRef>();

  const handleDialog = useCallback(() => {
    if (!dialogRef.current) return;

    dialogRef.current!.openDialog();
  }, [dialogRef]);

  return {
    dialogRef,
    handleDialog
  };
};

export default useDialogParent;
