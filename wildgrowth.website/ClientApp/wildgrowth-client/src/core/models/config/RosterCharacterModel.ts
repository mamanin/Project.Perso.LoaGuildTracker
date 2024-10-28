import TrackerItemModel from '../tracker/TrackerItemModel.ts';

type RosterCharacterModel = {
  id: string;
  class: string;
  name: string;
  iLvl: string;
  tracker: TrackerItemModel[];
}

export default RosterCharacterModel;