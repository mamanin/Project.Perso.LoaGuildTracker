import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement } from 'react';
import CustomSvgIcon from '../../components/shared/CustomSvgIcon.tsx';

const build = <T extends Record<string, any>>(cell: TableCellModel<T>) =>
  createElement(CustomSvgIcon, {
    url: cell.item[cell.key],
    size: 'small'
  });

export const svgIconBuilder = {
  build
};
