import { SxProps } from "@mui/system";
import { Theme } from "@mui/material";

type TableContentModel<B, D extends object> = {
  key: string;
  startItem: B;
  data: D[];
  style: SxProps<Theme>;
}

export default TableContentModel;
