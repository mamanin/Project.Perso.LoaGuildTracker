import MuiAlert from '@mui/material/Alert';
import Snackbar from '@mui/material/Snackbar';
import { useDispatch, useSelector } from 'react-redux';
import { closeSnackbarState } from '@/core/stores/features/appStateSlice.ts';
import type { RootState } from '@/core/stores/store.ts';

const SnackBar = () => {
  const { snackbar, handleClose } = useSnackBar();

  return (
    <Snackbar
      anchorOrigin={{ horizontal: 'center', vertical: 'top' }}
      autoHideDuration={2000}
      className={'min-w-[16rem]'}
      onClose={handleClose}
      open={snackbar.isOpen}>
      <MuiAlert
        className={'w-full'}
        elevation={6}
        onClose={handleClose}
        severity={snackbar.type}
        variant='filled'>
        {snackbar.label}
      </MuiAlert>
    </Snackbar>
  );
};

const useSnackBar = () => {
  const { snackbar } = useSelector((state: RootState) => state.appState);

  const dispatch = useDispatch();

  const handleClose = () => dispatch(closeSnackbarState());

  return { handleClose, snackbar };
};

export default SnackBar;
