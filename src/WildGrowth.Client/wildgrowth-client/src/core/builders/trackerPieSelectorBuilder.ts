import { createElement } from 'react';
import TrackerPieSelectorManager from '../../components/app/tracker/TrackerPieSelectorManager.tsx';
import TableCellModel from '../models/common/TableCellModel.ts';
import CharacterTrackerDisplayModel from '../models/tracker/CharacterTrackerDisplayModel.ts';
import CharacterTrackerOptionsModel from "../models/tracker/CharacterTrackerOptionsModel.ts";

export type TrackerPieSelectorBuilderOptionsItem = Record<string, never>;

// eslint-disable-next-line @typescript-eslint/no-unused-vars
const build = (cell: TableCellModel<CharacterTrackerDisplayModel>, options: CharacterTrackerOptionsModel, _: TrackerPieSelectorBuilderOptionsItem) =>
  createElement(TrackerPieSelectorManager, {
    cell: cell,
    options: options
  });

export const trackerPieSelectorBuilder = {
  build
};
