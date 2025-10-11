import { TableCell, type Theme, Typography } from '@mui/material';
import type { SxProps } from '@mui/system';
import type TableColumnModel from '@/core/models/common/table/TableColumnModel.ts';
import type TableOptionModel from '@/core/models/common/table/TableOptionModel.ts';

type HeaderTableCellProps<TData extends object> = {
  options: TableOptionModel<TData>;
  col: TableColumnModel<TData>;
};

const HeaderTableCell = <TData extends object>(props: HeaderTableCellProps<TData>) => {
  return (
    <TableCell
      sx={{ ...props.col._options.cells, ...props.col._options.headerCells } as SxProps<Theme>}>
      <Typography variant='subtitle2'>{props.col._label}</Typography>
    </TableCell>
  );
};

export default HeaderTableCell;
