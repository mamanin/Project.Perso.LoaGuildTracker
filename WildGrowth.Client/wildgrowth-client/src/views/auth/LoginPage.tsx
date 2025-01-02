import { useMsal } from '@azure/msal-react';

const LoginPage = () => {
  const { instance } = useMsal();

  const initializeSignIn = () => {
    instance.loginRedirect().then();
  };

  return (
    <>
      LoginPage
      <div onClick={initializeSignIn}>Sign in</div>
    </>
  );
};

export default LoginPage;