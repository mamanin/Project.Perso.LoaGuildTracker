import { FunctionComponentElement } from 'react';
import TableCellModel from './TableCellModel.ts';
import { SvgIcon } from '@mui/material';

class TableColumnModel<T> {
  readonly _key: string;
  readonly _label: string;
  readonly _layoutBuilder: (cell: TableCellModel<T>) => FunctionComponentElement<any>;
  readonly _isDisplay: boolean;

  constructor(
    key: string,
    label: string,
    layoutBuilder: (cell: TableCellModel<T>) => FunctionComponentElement<any>,
    isDisplay: boolean = true) {
    this._key = key;
    this._label = label;
    this._layoutBuilder = layoutBuilder;
    this._isDisplay = isDisplay;
  }
}

export default TableColumnModel;