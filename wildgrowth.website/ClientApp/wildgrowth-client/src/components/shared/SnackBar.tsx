import * as React from "react";
import Snackbar from '@mui/material/Snackbar';
import MuiAlert from '@mui/material/Alert';
import {useDispatch, useSelector} from "react-redux";
import {RootState} from "../../core/stores/store";
import {closeSnackbarState} from "../../core/stores/features/appStateSlice";

const SnackBar = () => {
    const dispatch = useDispatch();

    const {snackbarState} = useSelector((state: RootState) => state.appState);

    const handleClose = () => {
        dispatch(closeSnackbarState());
    };

    return (
        <Snackbar
            className={"min-w-[250px]"}
            open={snackbarState.isOpen}
            autoHideDuration={5000}
            onClose={handleClose}
            anchorOrigin={{
                vertical: "top",
                horizontal: "center"
            }}>
          <MuiAlert
            className={"w-full"}
            elevation={6}
            variant="filled"
            onClose={handleClose}
            severity={snackbarState.type}>
            {snackbarState.label}
          </MuiAlert>
        </Snackbar>

    );
};

export default SnackBar;
