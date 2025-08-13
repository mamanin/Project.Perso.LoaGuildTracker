import PubSubEventEnum from "@/core/models/common/pubsub/PubSubEventEnum.ts";
import PubSubEventModel from "@/core/models/common/pubsub/PubSubEventModel.ts";
import CharacterTrackerUpdatedModel from "@/core/models/tracker/CharacterTrackerUpdatedModel.ts";

type CharacterTrackerUpdatedEventModel = CharacterTrackerUpdatedModel & PubSubEventModel & {
  eventName: PubSubEventEnum.CharacterTrackerUpdated;
}

export default CharacterTrackerUpdatedEventModel;
