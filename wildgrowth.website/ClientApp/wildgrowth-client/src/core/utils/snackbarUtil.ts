import SnackbarTypeEnum from "../models/common/SnackbarTypeEnum";
import {setSnackbarState} from "../stores/features/appStateSlice";
import {store} from "../stores/store";

const snackbarDisplay = (label: string, type: SnackbarTypeEnum) => {
    store.dispatch(setSnackbarState({
        isOpen: true,
        label: label,
        type: type
    }));
}

const snackbarSuccess = (label: string) =>
    snackbarDisplay(label, SnackbarTypeEnum.Success);

const snackbarError = (label?: string) =>
    snackbarDisplay(
        label ?? "Une erreur est survenue.",
        SnackbarTypeEnum.Error);

const snackbarInformation = (label: string) =>
    snackbarDisplay(label, SnackbarTypeEnum.Information);

const snackbarWarning = (label: string) =>
    snackbarDisplay(label, SnackbarTypeEnum.Warning);

export default {
    snackbarSuccess,
    snackbarError,
    snackbarInformation,
    snackbarWarning
}