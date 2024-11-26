import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement } from 'react';
import CustomLabel from '../../components/shared/CustomLabel.tsx';
import { Variant } from '@mui/material/styles/createTypography';
import { SxProps } from '@mui/system';
import { Theme } from '@mui/material';

export type LabelBuilderItem = {
  key: string;
  item: any;
}

export type LabelBuilderOptionsItem = {
  variant?: Variant | undefined;
  style?: SxProps<Theme>;
}

const build = (options: LabelBuilderOptionsItem, cell: TableCellModel<LabelBuilderItem>) =>
  createElement(CustomLabel, {
    value: cell.item[cell.key],
    ...options
  });

export const labelBuilder = {
  build
};