import type PubSubEventEnum from '@/core/models/common/pubsub/PubSubEventEnum.ts';
import type PubSubEventModel from '@/core/models/common/pubsub/PubSubEventModel.ts';
import type CharacterTrackerUpdatedModel from '@/core/models/tracker/CharacterTrackerUpdatedModel.ts';

type CharacterTrackerUpdatedEventModel = CharacterTrackerUpdatedModel &
  PubSubEventModel & {
    eventName: PubSubEventEnum.CharacterTrackerUpdated;
  };

export default CharacterTrackerUpdatedEventModel;
