import { Box } from '@mui/material';
import colorConfig from '@/core/configs/colorConfig.ts';

type ClickHandlerProps = { zIndex: number; handleClick: () => void };

const ClickHandler = (props: ClickHandlerProps) => {
  return (
    <Box
      className={'fixed top-0 left-0 h-screen w-screen opacity-50'}
      onClick={props.handleClick}
      sx={{ backgroundColor: colorConfig.app.backgroundColor, zIndex: props.zIndex }}
    />
  );
};

export default ClickHandler;
