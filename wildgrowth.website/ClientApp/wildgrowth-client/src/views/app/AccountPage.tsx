import { Box } from '@mui/material';
import ItemCard from '../../components/shared/ItemCard.tsx';

const AccountPage = () => {
  return (
    <Box
      className={'w-full h-full p-3'}>
      <Box
        className={'w-[300px] h-full'}>
        <ItemCard/>

      </Box>
    </Box>
  );
};

export default AccountPage;