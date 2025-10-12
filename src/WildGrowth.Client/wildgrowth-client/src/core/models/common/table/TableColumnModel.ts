import type { Theme } from '@mui/material';
import type { SxProps } from '@mui/system';
import type { FunctionComponent, ReactElement } from 'react';
import type TableCellModel from '@/core/models/common/table/TableCellModel.ts';

class TableColumnModel<TItem extends object> {
  readonly _key: keyof TItem;
  readonly _label: string;
  readonly _layoutBuilder: (
    cell: TableCellModel<TItem>,
    options?: unknown,
  ) => ReactElement<object, FunctionComponent<object>>;
  readonly _options: {
    isFixed: boolean;
    isHidden: boolean;
    order: number;
    cells?: SxProps<Theme>;
    headerCells?: SxProps<Theme>;
    bodyCells?: SxProps<Theme>;
  };

  constructor(
    key: keyof TItem,
    label: string,
    layoutBuilder: (
      cell: TableCellModel<TItem>,
      options?: unknown,
    ) => ReactElement<object, FunctionComponent<object>>,
    options?: {
      isFixed?: boolean;
      isHidden?: boolean;
      order?: number;
      cells?: SxProps<Theme>;
      headerCells?: SxProps<Theme>;
      bodyCells?: SxProps<Theme>;
    },
  ) {
    this._key = key;
    this._label = label;
    this._layoutBuilder = layoutBuilder;
    this._options = {
      isFixed: false,
      isHidden: false,
      order: 0,
      ...options,
    };
  }
}

export default TableColumnModel;
