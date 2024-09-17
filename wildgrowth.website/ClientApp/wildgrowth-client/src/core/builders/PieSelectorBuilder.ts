import TrackerItemModel from '../models/tracker/TrackerItemModel.ts';
import { createElement } from 'react';
import PieSelectorManager from '../../components/shared/PieSelectorManager.tsx';

const build = (trackerItem: TrackerItemModel) =>
  createElement(PieSelectorManager, {
    trackerItem: trackerItem
  });

export default {
  build
};