import PubSubEventEnum from "@/core/models/common/PubSubEventEnum.ts";
import PubSubEventModel from "@/core/models/common/PubSubEventModel.ts";
import CharacterTrackerUpdatedModel from "@/core/models/tracker/CharacterTrackerUpdatedModel.ts";

type CharacterTrackerUpdatedEventModel = CharacterTrackerUpdatedModel & PubSubEventModel & {
  eventName: PubSubEventEnum.CharacterTrackerUpdated;
}

export default CharacterTrackerUpdatedEventModel;
