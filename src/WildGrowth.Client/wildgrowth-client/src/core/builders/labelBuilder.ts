import TableCellModel from "@/core/models/common/table/TableCellModel.ts";
import { Theme, Typography, TypographyVariant } from '@mui/material';
import { SxProps } from '@mui/system';
import { createElement } from 'react';

export type LabelBuilderOptionsItem = {
  variant?: TypographyVariant;
  style?: SxProps<Theme>;
}

const build = <TItem extends object>(cell: TableCellModel<TItem>, options: LabelBuilderOptionsItem) =>
  createElement(
    Typography,
    {
      variant: options.variant,
      sx: options.style,
      className: 'overflow-hidden text-ellipsis'
    },
    (cell.item[cell.key] as string)
  );

export const labelBuilder = {
  build
};
