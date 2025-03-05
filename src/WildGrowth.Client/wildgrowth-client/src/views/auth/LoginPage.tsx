import useMsalService from "../../core/hooks/common/msalServiceHook.ts";

const LoginPage = () => {
  const { login } = useMsalService();

  return (
    <>
      LoginPage
      <div onClick={login}>Sign in</div>
    </>
  );
};

export default LoginPage;
