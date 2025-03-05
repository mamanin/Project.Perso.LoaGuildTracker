import { Box, CircularProgress } from "@mui/material";

type LoaderProps = {
  size?: number;
  isFitLoader?: boolean;
}

const Loader = (props: LoaderProps) => {
  return (
    <Box
      className={
        (props.isFitLoader
            ? `w-fit`
            : 'w-full h-full max-h-[300px] flex items-center justify-center'
        )}
      sx={
        props.isFitLoader
          ? {
            height: `${props.size ?? 40}px`
          }
          : undefined
      }>
      <CircularProgress size={props.size ?? 40}/>
    </Box>
  );
};

export default Loader;
