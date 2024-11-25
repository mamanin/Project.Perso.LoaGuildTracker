import TrackerItemModel from './TrackerItemModel.ts';

type CharacterTrackerModel = {
  id: string;
  name: string;
  iLvl: string;
  classIcon: string;
  tracker: TrackerItemModel[];
}

export default CharacterTrackerModel;