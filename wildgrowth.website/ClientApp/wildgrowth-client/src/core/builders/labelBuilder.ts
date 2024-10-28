import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement } from 'react';
import CustomLabel from '../../components/shared/CustomLabel.tsx';

export type LabelBuilderItem = {
  key: string;
  item: any;
}

const build = (cell: TableCellModel<LabelBuilderItem>) =>
  createElement(CustomLabel, {
    value: cell.item[cell.key],
    fontWeight: 'bold'
  });

export const labelBuilder = {
  build
};