import { createElement } from 'react';
import TrackerPieSelectorManager from '../../components/app/tracker/TrackerPieSelectorManager.tsx';
import TableCellModel from '../models/common/TableCellModel.ts';
import CharacterTrackerDisplayModel from '../models/tracker/CharacterTrackerDisplayModel.ts';

const build = (cell: TableCellModel<CharacterTrackerDisplayModel>) =>
  createElement(TrackerPieSelectorManager, {
    cell: cell
  });

export const trackerPieSelectorBuilder = {
  build
};
