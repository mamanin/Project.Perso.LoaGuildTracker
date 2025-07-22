import { SxProps } from "@mui/system";
import { Theme } from "@mui/material";

type TrackerBodyTableItemModel = {
  pseudo: string;
  order: number;
  style: SxProps<Theme>;
}

export default TrackerBodyTableItemModel;
