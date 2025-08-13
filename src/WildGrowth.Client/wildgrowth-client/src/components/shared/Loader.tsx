import { Box, CircularProgress } from "@mui/material";

type LoaderProps = {
  size?: number;
  width?: "full";
}

const Loader = (props: LoaderProps) => {
  return (
    <Box
      className={
        ({
          "full": 'w-fit',
          "default": 'w-full h-full max-h-[300px] flex items-center justify-center'
        }[props.width ?? "default"])
      }
      sx={
        ({
          "full": { height: `${props.size ?? 40}px` },
          "default": undefined
        }[props.width ?? "default"])
      }>
      <CircularProgress size={props.size ?? 40}/>
    </Box>
  );
};

export default Loader;
