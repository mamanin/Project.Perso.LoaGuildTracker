import SnackbarTypeEnum from '@/core/models/common/SnackbarTypeEnum.ts';
import { setSnackbarState } from '@/core/stores/features/appStateSlice.ts';
import { store } from '@/core/stores/store.ts';

const snackbarDisplay = (label: string, type: SnackbarTypeEnum) =>
  store.dispatch(
    setSnackbarState({
      isOpen: true,
      label: label,
      type: type,
    }),
  );

export const snackbarSuccess = (label: string) => snackbarDisplay(label, SnackbarTypeEnum.Success);

export const snackbarError = (label?: string) =>
  snackbarDisplay(label ?? 'An error occurred. Please try again later.', SnackbarTypeEnum.Error);

export const snackbarInformation = (label: string) =>
  snackbarDisplay(label, SnackbarTypeEnum.Information);

export const snackbarWarning = (label: string) => snackbarDisplay(label, SnackbarTypeEnum.Warning);
