import { Box } from '@mui/material';
import colorConfig from '../../core/configs/colorConfig.ts';

type ClickHandlerProps = {
  zIndex: number;
  handleClick: () => void;
}

const ClickHandler = (props: ClickHandlerProps) => {
  return (
    <Box
      onClick={() => props.handleClick()}
      className={'fixed h-screen w-screen top-0 left-0 opacity-30'}
      sx={{
        backgroundColor: colorConfig.app.backgroundColor,
        zIndex: props.zIndex
      }} />
  );
}

export default ClickHandler;