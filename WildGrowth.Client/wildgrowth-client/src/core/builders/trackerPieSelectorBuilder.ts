import { createElement } from 'react';
import TrackerPieSelectorManager from '../../components/app/tracker/TrackerPieSelectorManager.tsx';
import TableCellModel from '../models/common/TableCellModel.ts';
import CharacterTrackerModel from '../models/tracker/CharacterTrackerModel.ts';

const build = (cell: TableCellModel<CharacterTrackerModel>) =>
  createElement(TrackerPieSelectorManager, {
    cell: cell
  });

export const trackerPieSelectorBuilder = {
  build
};