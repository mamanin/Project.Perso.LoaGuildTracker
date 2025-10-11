import type CharacterTrackerModel from '@/core/models/tracker/CharacterTrackerModel.ts';

type CharacterTrackerDisplayModel = CharacterTrackerModel & {
  icon: string;
};

export default CharacterTrackerDisplayModel;
