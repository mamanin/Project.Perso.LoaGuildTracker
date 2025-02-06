import { SxProps } from "@mui/system";
import { Theme } from "@mui/material";

type TableContentModel<B, D extends object> = {
  body: {
    key: string;
    item: B;
    style: SxProps<Theme>;
  };
  data: D[];
}

export default TableContentModel;
