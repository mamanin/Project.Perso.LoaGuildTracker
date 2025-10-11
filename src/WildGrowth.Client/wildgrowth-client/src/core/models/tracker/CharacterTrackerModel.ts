import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';

type CharacterTrackerModel = {
  id: string;
  classType: string;
  name: string;
  iLvl: string;
  tracker: TrackerItemModel[];
};

export default CharacterTrackerModel;
