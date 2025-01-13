import { Box, CircularProgress } from "@mui/material";

const Loader = () => {
  return (
    <Box className={"w-full h-full max-h-[300px] flex items-center justify-center"}>
      <CircularProgress size={40}/>
    </Box>
  );
};

export default Loader;
