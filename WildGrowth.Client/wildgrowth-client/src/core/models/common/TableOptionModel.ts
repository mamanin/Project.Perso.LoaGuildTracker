import TableColumnModel from './TableColumnModel.ts';
import { SxProps } from '@mui/system';
import { Theme } from '@mui/material';

class TableOptionModel<T extends Record<string, any>> {
  readonly _idRow: keyof T;
  readonly _columns: TableColumnModel<T>[];
  readonly _options: {
    container?: SxProps<Theme>
  };

  constructor(
    idRow: keyof T,
    columns: TableColumnModel<T>[],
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
