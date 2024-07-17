import SnackbarTypeEnum from "./SnackbarTypeEnum";

type SnackbarStateModel = {
    isOpen: boolean,
    label?: string,
    type?: SnackbarTypeEnum
}

export default SnackbarStateModel;
