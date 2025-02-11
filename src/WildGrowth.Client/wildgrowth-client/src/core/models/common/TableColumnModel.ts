import { FunctionComponentElement } from 'react';
import TableCellModel from './TableCellModel.ts';
import { Theme } from '@mui/material';
import { SxProps } from '@mui/system';

class TableColumnModel<T extends Record<string, any>> {
  readonly _key: keyof T;
  readonly _label: string;
  readonly _layoutBuilder: (cell: TableCellModel<T>, options?: unknown) => FunctionComponentElement<any>;
  readonly _options: {
    isFixed: boolean,
    isHidden: boolean,
    order: number,
    cells?: SxProps<Theme>,
    bodyCells?: SxProps<Theme>
  };

  constructor(
    key: keyof T,
    label: string,
    layoutBuilder: (cell: TableCellModel<T>, options?: unknown) => FunctionComponentElement<any>,
    options?: {
      isFixed?: boolean,
      isHidden?: boolean,
      order?: number,
      cells?: SxProps<Theme>,
      bodyCells?: SxProps<Theme>
    }) {
    this._key = key;
    this._label = label;
    this._layoutBuilder = layoutBuilder;
    this._options = {
      isFixed: false,
      isHidden: false,
      order: 0,
      ...options
    };
  }
}

export default TableColumnModel;
