import { createElement, type FunctionComponent, type ReactElement } from 'react';
import CustomSvgIcon from '@/components/shared/CustomSvgIcon.tsx';
import type TableCellModel from '@/core/models/common/table/TableCellModel.ts';

export type SvgIconBuilderOptionsItem = {
  size?: 'small' | 'medium';
};

const build = <TItem extends object>(
  cell: TableCellModel<TItem>,
  options: SvgIconBuilderOptionsItem,
) =>
  createElement(CustomSvgIcon, {
    url: cell.item[cell.key] as string,
    ...options,
  }) as ReactElement<object, FunctionComponent<object>>;

export const svgIconBuilder = {
  build,
};
