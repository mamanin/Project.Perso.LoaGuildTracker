import TableColumnModel from './TableColumnModel.ts';
import { SxProps } from '@mui/system';
import { Theme } from '@mui/material';

class TableOptionModel<T extends Record<string, any>> {
  readonly _idRow: string;
  readonly _columns: TableColumnModel<T>[];
  readonly _options: {
    tableContainer?: SxProps<Theme>
  };

  constructor(
    idRow: string,
    columns: TableColumnModel<T>[],
    options?: {
      tableContainer?: SxProps<Theme>
    }) {
    this._idRow = idRow;
    this._columns = columns;
    this._options = {
      ...options
    };
  }
}

export default TableOptionModel;
