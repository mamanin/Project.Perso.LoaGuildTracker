import { Theme } from "@mui/material";
import { SxProps } from "@mui/system";

type TrackerBodyTableItemModel = {
  pseudo: string;
  order: number;
  style: SxProps<Theme>;
}

export default TrackerBodyTableItemModel;
