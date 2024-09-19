import { FunctionComponentElement } from 'react';

class TableColumnModel<T> {
  readonly _key: string;
  readonly _label: string;
  readonly _layoutBuilder: (o: T) => FunctionComponentElement<unknown>;
  readonly _isDisplay: boolean;

  constructor(
    key: string,
    label: string,
    layoutBuilder: (o: T) => FunctionComponentElement<unknown>,
    isDisplay: boolean = true) {
    this._key = key;
    this._label = label;
    this._layoutBuilder = layoutBuilder;
    this._isDisplay = isDisplay;
  }
}

export default TableColumnModel;