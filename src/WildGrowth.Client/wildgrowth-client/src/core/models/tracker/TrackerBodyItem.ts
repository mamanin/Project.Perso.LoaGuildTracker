import { SxProps } from "@mui/system";
import { Theme } from "@mui/material";

type TrackerBodyItem = {
  pseudo: string;
  order: number;
  style: SxProps<Theme>;
}

export default TrackerBodyItem;
