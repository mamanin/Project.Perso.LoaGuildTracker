import { TableCell, type Theme } from '@mui/material';
import type { SxProps } from '@mui/system';
import type TableColumnModel from '@/core/models/common/table/TableColumnModel.ts';
import type TableOptionModel from '@/core/models/common/table/TableOptionModel.ts';

type BodyTableCellProps<TData extends object, TOptions> = {
  options: TableOptionModel<TData>;
  row: TData;
  col: TableColumnModel<TData>;
  bodyOptions?: TOptions | undefined;
};

const BodyTableCell = <TData extends object, TOptions>(
  props: BodyTableCellProps<TData, TOptions>,
) => {
  return (
    <TableCell
      sx={{ ...props.col._options.cells, ...props.col._options.bodyCells } as SxProps<Theme>}>
      {props.col._layoutBuilder({ item: props.row, key: props.col._key }, props.bodyOptions)}
    </TableCell>
  );
};

export default BodyTableCell;
