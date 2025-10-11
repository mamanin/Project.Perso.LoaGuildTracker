import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';

type CharacterTrackerUpdatedModel = {
  userId: string;
  characterId: string;
  trackerItem: TrackerItemModel;
};

export default CharacterTrackerUpdatedModel;
