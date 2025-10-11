import { TableRow } from '@mui/material';
import BodyTableCell from '@/components/shared/table/BodyTableCell.tsx';
import type TableOptionModel from '@/core/models/common/table/TableOptionModel.ts';

type BodyTableRowProps<TData extends object, TOptions> = {
  options: TableOptionModel<TData>;
  row: TData;
  bodyOptions?: TOptions | undefined;
};

const BodyTableRow = <TData extends object, TOptions>(
  props: BodyTableRowProps<TData, TOptions>,
) => {
  return (
    <TableRow>
      {props.options._columns.map(
        col =>
          !col._options.isHidden && (
            <BodyTableCell
              bodyOptions={props.bodyOptions}
              col={col}
              key={`${col._key as string}-${props.row[props.options._idRow]}-body-cell`}
              options={props.options}
              row={props.row}
            />
          ),
      )}
    </TableRow>
  );
};
export default BodyTableRow;
