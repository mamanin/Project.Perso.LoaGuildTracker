import { Box, Button } from '@mui/material';
import { useMsal } from '@azure/msal-react';

const LoginPage = () => {
  const { instance, accounts } = useMsal();

  console.log('accounts LoginPage', accounts);

  const auth = () => {
    instance.loginRedirect()
      .then(() => {
        console.log('loginRedirect success');
      });
  };

  return (
    <Box className={'w-full h-full'}>
      <Button onClick={() => auth()}>Login</Button>
    </Box>
  );
};

export default LoginPage;