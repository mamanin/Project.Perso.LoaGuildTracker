import { Box } from '@mui/material';
import useMsalService from '@/core/hooks/common/msalServiceHook.ts';

const LoginPage = () => {
  const { login } = useMsalService();

  return (
    <>
      LoginPage
      <Box onClick={login}>Sign in</Box>
    </>
  );
};

export default LoginPage;
