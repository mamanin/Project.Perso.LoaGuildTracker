import { createElement } from 'react';
import TrackerPieSelectorManager from '../../components/app/tracker/TrackerPieSelectorManager.tsx';
import TableCellModel from '../models/common/TableCellModel.ts';
import CharacterTrackerDisplayModel from '../models/tracker/CharacterTrackerDisplayModel.ts';

export type TrackerPieSelectorBuilderOptionsItem = Record<string, never>;

const build = (cell: TableCellModel<CharacterTrackerDisplayModel>, _ :TrackerPieSelectorBuilderOptionsItem) =>
  createElement(TrackerPieSelectorManager, {
    cell: cell
  });

export const trackerPieSelectorBuilder = {
  build
};
