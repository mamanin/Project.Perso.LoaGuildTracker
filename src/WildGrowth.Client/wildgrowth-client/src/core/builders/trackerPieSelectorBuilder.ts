import { createElement, type FunctionComponent, type ReactElement } from 'react';
import TrackerPieSelectorManager from '@/components/app/tracker/TrackerPieSelectorManager.tsx';
import type TableCellModel from '@/core/models/common/table/TableCellModel.ts';
import type CharacterTrackerDisplayModel from '@/core/models/tracker/CharacterTrackerDisplayModel.ts';
import type CharacterTrackerOptionsModel from '@/core/models/tracker/CharacterTrackerOptionsModel.ts';

export type TrackerPieSelectorBuilderOptionsItem = Record<string, never>;

const build = (
  cell: TableCellModel<CharacterTrackerDisplayModel>,
  options: CharacterTrackerOptionsModel,
  _: TrackerPieSelectorBuilderOptionsItem,
) =>
  createElement(TrackerPieSelectorManager, {
    cell: cell,
    options: options,
  }) as ReactElement<object, FunctionComponent<object>>;

export const trackerPieSelectorBuilder = {
  build,
};
