import CustomSvgIcon from "@/components/shared/CustomSvgIcon.tsx";
import TableCellModel from "@/core/models/common/TableCellModel.ts";
import { createElement, FunctionComponent, ReactElement } from 'react';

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
