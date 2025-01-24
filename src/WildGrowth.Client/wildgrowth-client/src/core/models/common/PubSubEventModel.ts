import PubSubEventEnum from "./PubSubEventEnum.ts";
import TrackerItemModel from "../tracker/TrackerItemModel.ts";

type PubSubEventModel = {
  eventName: PubSubEventEnum.CharacterTrackerUpdated;
  userId: string;
  characterId: string;
  trackerItem: TrackerItemModel;
}

export default PubSubEventModel;
