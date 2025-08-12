import CustomLabel from "@/components/shared/CustomLabel.tsx";
import TableCellModel from "@/core/models/common/table/TableCellModel.ts";
import { Theme, TypographyVariant } from '@mui/material';
import { SxProps } from '@mui/system';
import { createElement, FunctionComponent, ReactElement } from 'react';

export type LabelBuilderOptionsItem = {
  variant?: TypographyVariant;
  style?: SxProps<Theme>;
}

const build = <TItem extends object>(cell: TableCellModel<TItem>, options: LabelBuilderOptionsItem) =>
  createElement(CustomLabel, {
    value: cell.item[cell.key] as string,
    ...options
  }) as ReactElement<object, FunctionComponent<object>>;

export const labelBuilder = {
  build
};
