import TableColumnModel from "@/core/models/common/table/TableColumnModel.ts";
import { Theme } from '@mui/material';
import { SxProps } from '@mui/system';

class TableOptionModel<TData extends object> {
  readonly _idRow: keyof TData;
  readonly _columns: TableColumnModel<TData>[];
  readonly _options: {
    container?: SxProps<Theme>
  };

  constructor(
    idRow: keyof TData,
    columns: TableColumnModel<TData>[],
    options?: {
      container?: SxProps<Theme>
    }) {
    this._idRow = idRow;
    this._columns = columns;
    this._options = {
      ...options
    };
  }
}

export default TableOptionModel;
