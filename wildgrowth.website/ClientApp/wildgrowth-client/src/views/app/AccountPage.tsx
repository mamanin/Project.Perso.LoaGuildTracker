import { Box } from '@mui/material';
import CharacterCard from '../../components/app/account/CharacterCard.tsx';

const AccountPage = () => {
  return (
    <Box
      className={'w-full h-full p-3'}>
      <Box
        className={'w-[300px] h-full'}>
        <CharacterCard/>

      </Box>
    </Box>
  );
};

export default AccountPage;