import TableColumnModel from "@/core/models/common/table/TableColumnModel.ts";
import TableOptionModel from "@/core/models/common/table/TableOptionModel.ts";
import { TableCell, Theme } from "@mui/material";
import { SxProps } from "@mui/system";

type BodyTableCellProps<TData extends object, TOptions> = {
  options: TableOptionModel<TData>;
  row: TData;
  col: TableColumnModel<TData>;
  bodyOptions?: TOptions | undefined;
}

const BodyTableCell = <TData extends object, TOptions>(props: BodyTableCellProps<TData, TOptions>) => {
  return (
    <TableCell
      sx={{
        ...props.col._options.cells,
        ...props.col._options.bodyCells
      } as SxProps<Theme>}>
      {
        props.col._layoutBuilder({
            key: props.col._key,
            item: props.row
          },
          props.bodyOptions
        )
      }
    </TableCell>
  );
};

export default BodyTableCell;
