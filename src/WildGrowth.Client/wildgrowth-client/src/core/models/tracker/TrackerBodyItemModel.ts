import { SxProps } from "@mui/system";
import { Theme } from "@mui/material";

type TrackerBodyItemModel = {
  pseudo: string;
  order: number;
  style: SxProps<Theme>;
}

export default TrackerBodyItemModel;
