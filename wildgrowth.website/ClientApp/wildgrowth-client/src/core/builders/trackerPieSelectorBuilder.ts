import TrackerItemModel from '../models/tracker/TrackerItemModel.ts';
import { createElement } from 'react';
import TrackerPieSelectorManager from '../../components/app/tracker/TrackerPieSelectorManager.tsx';

const build = (trackerItem: TrackerItemModel) =>
  createElement(TrackerPieSelectorManager, {
    trackerItem: trackerItem
  });

export const trackerPieSelectorBuilder = {
  build
};