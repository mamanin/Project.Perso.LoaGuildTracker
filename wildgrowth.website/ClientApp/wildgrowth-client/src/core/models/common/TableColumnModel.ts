import { FunctionComponentElement } from 'react';
import TableCellModel from './TableCellModel.ts';

class TableColumnModel<T> {
  readonly _key: string;
  readonly _label: string;
  readonly _layoutBuilder: (cell: TableCellModel<T>) => FunctionComponentElement<any>;
  readonly _isDisplay: boolean;
  readonly _isFixed: boolean;
  readonly _order?: number;

  constructor(
    key: string,
    label: string,
    layoutBuilder: (cell: TableCellModel<T>) => FunctionComponentElement<any>,
    options?: {
      isFixed?: boolean,
      isDisplay?: boolean,
      order?: number
    }) {
    this._key = key;
    this._label = label;
    this._layoutBuilder = layoutBuilder;
    this._isFixed = options?.isFixed ?? false;
    this._isDisplay = options?.isDisplay ?? true;
    this._order = options?.order;
  }
}

export default TableColumnModel;