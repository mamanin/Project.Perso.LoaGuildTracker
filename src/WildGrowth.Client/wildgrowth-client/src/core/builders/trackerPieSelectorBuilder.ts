import TrackerPieSelectorManager from "@/components/app/tracker/TrackerPieSelectorManager.tsx";
import TableCellModel from "@/core/models/common/table/TableCellModel.ts";
import CharacterTrackerDisplayModel from "@/core/models/tracker/CharacterTrackerDisplayModel.ts";
import CharacterTrackerOptionsModel from "@/core/models/tracker/CharacterTrackerOptionsModel.ts";
import { createElement, FunctionComponent, ReactElement } from 'react';

export type TrackerPieSelectorBuilderOptionsItem = Record<string, never>;

const build = (cell: TableCellModel<CharacterTrackerDisplayModel>, options: CharacterTrackerOptionsModel, _: TrackerPieSelectorBuilderOptionsItem) =>
  createElement(
    TrackerPieSelectorManager,
    {
      cell: cell,
      options: options
    }
  ) as ReactElement<object, FunctionComponent<object>>;

export const trackerPieSelectorBuilder = {
  build
};
