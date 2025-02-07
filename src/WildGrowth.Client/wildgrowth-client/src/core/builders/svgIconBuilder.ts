import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement } from 'react';
import CustomSvgIcon from '../../components/shared/CustomSvgIcon.tsx';

export type SvgIconBuilderOptionsItem = Record<string, never>;

// eslint-disable-next-line @typescript-eslint/no-unused-vars
const build = <T extends Record<string, any>>(cell: TableCellModel<T>, _: SvgIconBuilderOptionsItem) =>
  createElement(CustomSvgIcon, {
    url: cell.item[cell.key],
    size: 'small'
  });

export const svgIconBuilder = {
  build
};
