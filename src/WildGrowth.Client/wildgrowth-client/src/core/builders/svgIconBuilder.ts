import TableCellModel from '../models/common/TableCellModel.ts';
import { createElement, FunctionComponent, ReactElement } from 'react';
import CustomSvgIcon from '../../components/shared/CustomSvgIcon.tsx';

export type SvgIconBuilderOptionsItem = {
  size?: "small" | "medium";
}

const build = <T extends object>(cell: TableCellModel<T>, options: SvgIconBuilderOptionsItem) =>
  createElement(CustomSvgIcon, {
    url: cell.item[cell.key] as string,
    ...options
  }) as ReactElement<object, FunctionComponent<object>>;

export const svgIconBuilder = {
  build
};
