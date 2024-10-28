import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement } from 'react';
import CustomSvgIcon from '../../components/shared/CustomSvgIcon.tsx';

export type IconBuilderItem = {
  key: string;
  item: any;
}

const build = (cell: TableCellModel<IconBuilderItem>) =>
  createElement(CustomSvgIcon, {
    url: cell.item[cell.key]
  });

export const svgIconBuilder = {
  build
};