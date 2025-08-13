import BodyTableCell from "@/components/shared/table/BodyTableCell.tsx";
import TableOptionModel from "@/core/models/common/table/TableOptionModel.ts";
import { TableRow } from "@mui/material";

type BodyTableRowProps<TData extends object, TOptions> = {
  options: TableOptionModel<TData>;
  row: TData;
  bodyOptions?: TOptions | undefined;
}

const BodyTableRow = <TData extends object, TOptions>(props: BodyTableRowProps<TData, TOptions>) => {
  return (
    <TableRow>
      {
        props.options._columns.map((col) => (
          !col._options.isHidden && (
            <BodyTableCell
              key={`${col._key as string}-${props.row[props.options._idRow]}-body-cell`}
              options={props.options}
              row={props.row}
              col={col}
              bodyOptions={props.bodyOptions}/>
          )
        ))
      }
    </TableRow>
  );
};
export default BodyTableRow;
