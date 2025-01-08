import TrackerItemModel from "./TrackerItemModel.ts";

type CharacterTrackerModel = {
  id: string;
  characterId: string;
  classType: string;
  name: string;
  iLvl: string;
  tracker: TrackerItemModel[];
}

export default CharacterTrackerModel;
