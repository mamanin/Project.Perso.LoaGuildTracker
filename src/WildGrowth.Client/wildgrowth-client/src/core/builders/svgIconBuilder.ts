import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement } from 'react';
import CustomSvgIcon from '../../components/shared/CustomSvgIcon.tsx';

export type SvgIconBuilderOptionsItem = {
  size?: "small" | "medium";
}

const build = <T extends Record<string, any>>(cell: TableCellModel<T>, options: SvgIconBuilderOptionsItem) =>
  createElement(CustomSvgIcon, {
    url: cell.item[cell.key],
    ...options
  });

export const svgIconBuilder = {
  build
};
