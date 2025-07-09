import PubSubEventModel from "../common/PubSubEventModel.ts";
import PubSubEventEnum from "../common/PubSubEventEnum.ts";
import TrackerItemModel from "./TrackerItemModel.ts";
import CharacterTrackerUpdatedModel from "./CharacterTrackerUpdatedModel.ts";

type CharacterTrackerUpdatedEventModel = CharacterTrackerUpdatedModel & PubSubEventModel & {
  eventName: PubSubEventEnum.CharacterTrackerUpdated;
}

export default CharacterTrackerUpdatedEventModel;
