import type SnackbarTypeEnum from '@/core/models/common/SnackbarTypeEnum.ts';

type SnackbarStateModel = {
  isOpen: boolean;
  label?: string;
  type?: SnackbarTypeEnum;
};

export default SnackbarStateModel;
