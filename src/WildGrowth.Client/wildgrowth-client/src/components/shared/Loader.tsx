import { Box, CircularProgress } from '@mui/material';

type LoaderProps = { size?: number; width?: 'full' };

const Loader = (props: LoaderProps) => {
  return (
    <Box
      className={
        { default: 'flex h-full max-h-[300px] w-full items-center justify-center', full: 'w-fit' }[
          props.width ?? 'default'
        ]
      }
      sx={
        { default: undefined, full: { height: `${props.size ?? 40}px` } }[props.width ?? 'default']
      }>
      <CircularProgress size={props.size ?? 40} />
    </Box>
  );
};

export default Loader;
