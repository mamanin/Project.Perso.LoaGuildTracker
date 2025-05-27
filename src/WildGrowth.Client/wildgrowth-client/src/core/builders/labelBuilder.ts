import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement } from 'react';
import CustomLabel from '../../components/shared/CustomLabel.tsx';
import { SxProps } from '@mui/system';
import { Theme, TypographyVariant } from '@mui/material';

export type LabelBuilderOptionsItem = {
  variant?: TypographyVariant;
  style?: SxProps<Theme>;
}

const build = <T extends object>(cell: TableCellModel<T>, options: LabelBuilderOptionsItem) =>
  createElement(CustomLabel, {
    value: cell.item[cell.key] as string,
    ...options
  });

export const labelBuilder = {
  build
};
