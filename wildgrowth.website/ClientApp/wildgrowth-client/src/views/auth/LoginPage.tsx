import { Box, Button } from '@mui/material';
import { useMsal } from '@azure/msal-react';

const LoginPage = () => {
  const { instance, accounts } = useMsal();

  const authP = () => {
    instance.loginPopup()
      .then(() => {
        console.log('loginRedirect success');
      });
  };

  const authR = () => {
    instance.loginRedirect()
      .then(() => {
        console.log('loginRedirect success');
      });
  };

  const token = () => {
    instance.acquireTokenByCode({
      code: 'eyJraWQiOiJjcGltY29yZV8wOTI1MjAxNSIsInZlciI6IjEuMCIsInppcCI6IkRlZmxhdGUiLCJzZXIiOiIxLjAifQ..-2m-7vH9Twkucufm.BRiECVM3LASJxkMB0XwwcVXhpAP_jRmLg2wUZ-JZFpXaX-eBg3YaqSiRtLkodcqB9CwBpErXRs1U76HAwmPb4z3YbOrUuaeNNhE8c8hq2CdoWjFC81hPF_L_nrlzYDNfGI7RvZADXm7q_mcpB6-rSqLjYHSAOJWrzFLrOJM8P7xXnhHLGjPp58BHg7gHc45jxQZ4GOeF59hPdLQPw6EN_DEwXEGmguszuZJglMRxuwSCaahXYNt246N3jNCAiFU1AfhqjyFS2aI8eC-Z53QU7qAkkmVfxvn1O-JUbhtd7HEnzW-xPgcm9ZyvKzpEYKM5eoXloiE2HOh9lvRv_I2q_VHyzexhSNffEkGwERF-FqLBds8YpMsNbDZ1J3oJK1PIrPGt6PCvFPwUb1aKk6E0PFxODxFJfmfRSl0iRzsMCbnl6IbvQa_XXIJZBmafd8BT8h8hgc2qhnWk_vbC10so7aAmzRdUIoZ0cMno5JT4r9YrNN_wRfFkph3-sRqjj1wAh_-1JCRlN5p26r1hZssoKnxWcdey-p5sH2-J_4eo0F3e6tU7puczhSyI5c1g3j5_HGmggYUfRVFkdW0vSBH6JqFVcs4_ORlOHcy7YNgJt2UAzZ3MyFJwMn4wlZiaZsl8Hnkzkwe_vzDZsGh52tDajKrStrX8VVO1U7cU0_ib.Ydz07IdH2Td0C2iKFJLWWg',
      redirectUri: 'http://localhost:3000',
    }).then((response) => {
      console.log(response);
    });
  }

  return (
    <Box className={'w-full h-full'}>
      <Button onClick={() => authP()}>LoginP</Button>
      <Button onClick={() => authR()}>LoginR</Button>
      <Button onClick={() => token()}>Token</Button>
    </Box>
  );
};

export default LoginPage;