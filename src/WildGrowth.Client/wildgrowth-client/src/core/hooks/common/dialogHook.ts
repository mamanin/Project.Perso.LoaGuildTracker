import DialogRef from "@/core/models/common/DialogRef";
import { ForwardedRef, useImperativeHandle, useState } from "react";

const useDialog = (ref: ForwardedRef<DialogRef | undefined>) => {
  const [isOpen, setIsOpen] = useState<boolean>(false);

  useImperativeHandle(ref, (): DialogRef => ({
    openDialog
  }));

  const openDialog = () =>
    setIsOpen(true);

  return {
    isOpen,
    setIsOpen
  };
};

export default useDialog;
