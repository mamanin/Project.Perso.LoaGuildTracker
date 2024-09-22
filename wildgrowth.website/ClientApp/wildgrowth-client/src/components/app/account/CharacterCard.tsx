import { Box, Typography } from '@mui/material';
import assets from '../../../core/assets';
import EditIcon from '@mui/icons-material/Edit';

const CharacterCard = () => {
  return (
    <Box
      className={'flex flex-col-reverse clickable relative w-full px-3 py-2 bg-cover bg-center bg-no-repeat rounded-xl'}
      sx={{
        aspectRatio: '2/1',
        backgroundImage: `url(${assets.tmp.loa_class})`,
        '& .hidden-child' : {
          visibility: 'hidden'
        },
        '&:hover .hidden-child': {
          visibility: 'visible !important'
        }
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

      <EditIcon
        className="hidden-child absolute right-3 bottom-2"
        fontSize="small" />
    </Box>
  );
};

export default CharacterCard;