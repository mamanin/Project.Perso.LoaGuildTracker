import PubSubEventModel from "../common/PubSubEventModel.ts";
import PubSubEventEnum from "../common/PubSubEventEnum.ts";
import TrackerItemModel from "./TrackerItemModel.ts";

type CharacterTrackerUpdatedEventModel = PubSubEventModel & {
  eventName: PubSubEventEnum.CharacterTrackerUpdated;

  userId: string;
  characterId: string;
  trackerItem: TrackerItemModel;
}

export default CharacterTrackerUpdatedEventModel;
