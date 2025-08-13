import CustomSvgIcon from "@/components/shared/CustomSvgIcon.tsx";
import TableCellModel from "@/core/models/common/table/TableCellModel.ts";
import { createElement, FunctionComponent, ReactElement } from 'react';

export type SvgIconBuilderOptionsItem = {
  size?: "small" | "medium";
}

const build = <TItem extends object>(cell: TableCellModel<TItem>, options: SvgIconBuilderOptionsItem) =>
  createElement(
    CustomSvgIcon,
    {
      url: cell.item[cell.key] as string,
      ...options
    }
  ) as ReactElement<object, FunctionComponent<object>>;

export const svgIconBuilder = {
  build
};
