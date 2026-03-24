import React, { useRef, useCallback } from "react";
import { ConfirmDialog, type ConfirmDialogRef, type ConfirmOptions } from "../ui/ConfirmDialog";

interface UseConfirmReturn {
  ConfirmDialog: () => React.ReactElement;
  confirm: (options: ConfirmOptions) => Promise<boolean>;
}

export const useConfirm = (): UseConfirmReturn => {
  const confirmRef = useRef<ConfirmDialogRef>(null);

  const ConfirmDialogComponent = useCallback(() => {
    return <ConfirmDialog ref={confirmRef} />;
  }, []);

  const confirm = useCallback(async (options: ConfirmOptions): Promise<boolean> => {
    if (!confirmRef.current) {
      console.error("ConfirmDialog is not mounted");
      return false;
    }
    return confirmRef.current.confirm(options);
  }, []);

  return {
    ConfirmDialog: ConfirmDialogComponent,
    confirm,
  };
};
