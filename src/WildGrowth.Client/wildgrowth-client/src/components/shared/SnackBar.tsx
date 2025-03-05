import Snackbar from '@mui/material/Snackbar';
import MuiAlert from '@mui/material/Alert';
import { useDispatch, useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store';
import { closeSnackbarState } from '../../core/stores/features/appStateSlice';

const SnackBar = () => {
  const { snackbarState, handleClose } = useSnackBar();

  return (
    <Snackbar
      className={'min-w-[16rem]'}
      open={snackbarState.isOpen}
      autoHideDuration={2000}
      onClose={handleClose}
      anchorOrigin={{
        vertical: 'top',
        horizontal: 'center'
      }}>
      <MuiAlert
        className={'w-full'}
        elevation={6}
        variant="filled"
        onClose={handleClose}
        severity={snackbarState.type}>
        {snackbarState.label}
      </MuiAlert>
    </Snackbar>

  );
};

const useSnackBar = () => {
  const { snackbarState } = useSelector((state: RootState) => state.appState);

  const dispatch = useDispatch();

  const handleClose = () => {
    dispatch(closeSnackbarState());
  };
  
  return {
    snackbarState,
    handleClose
  }
}

export default SnackBar;
