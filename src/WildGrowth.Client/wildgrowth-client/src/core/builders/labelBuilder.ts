import { type Theme, Typography, type TypographyVariant } from '@mui/material';
import type { SxProps } from '@mui/system';
import { createElement } from 'react';
import type TableCellModel from '@/core/models/common/table/TableCellModel.ts';

export type LabelBuilderOptionsItem = {
  variant?: TypographyVariant;
  style?: SxProps<Theme>;
};

const build = <TItem extends object>(
  cell: TableCellModel<TItem>,
  options: LabelBuilderOptionsItem,
) =>
  createElement(
    Typography,
    {
      className: 'overflow-hidden text-ellipsis',
      sx: options.style,
      variant: options.variant,
    },
    cell.item[cell.key] as string,
  );

export const labelBuilder = {
  build,
};
