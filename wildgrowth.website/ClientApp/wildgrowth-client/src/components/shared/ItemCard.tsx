import { Box, Typography } from '@mui/material';
import assets from '../../core/assets';

const ItemCard = () => {
  return (
    <Box
      className={'flex flex-col-reverse w-full px-3 py-2 bg-cover bg-center bg-no-repeat rounded-xl'}
      sx={{
        aspectRatio: '2/1',
        backgroundImage: `url(${assets.tmp.loa_class})`
      }}>
      <Typography
        variant="h5"
        className={'ellipsis'}>
        1621
      </Typography>
      <Typography
        variant="h1"
        className={'ellipsis'}>
        Ekalypso
      </Typography>
      <Typography
        variant="h4"
        className={'ellipsis'}>
        Reaper
      </Typography>
    </Box>
  );
};

export default ItemCard;