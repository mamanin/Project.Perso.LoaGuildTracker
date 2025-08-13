import TableColumnModel from "@/core/models/common/table/TableColumnModel.ts";
import TableOptionModel from "@/core/models/common/table/TableOptionModel.ts";
import { TableCell, Theme, Typography } from "@mui/material";
import { SxProps } from "@mui/system";

type HeaderTableCellProps<TData extends object> = {
  options: TableOptionModel<TData>;
  col: TableColumnModel<TData>;
}

const HeaderTableCell = <TData extends object>(props: HeaderTableCellProps<TData>) => {
  return (
    <TableCell
      sx={{
        ...props.col._options.cells,
        ...props.col._options.headerCells
      } as SxProps<Theme>}>
      <Typography
        variant="subtitle2">
        {props.col._label}
      </Typography>
    </TableCell>
  );
};

export default HeaderTableCell;
