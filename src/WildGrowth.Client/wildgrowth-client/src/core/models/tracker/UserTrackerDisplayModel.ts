import type CharacterTrackerDisplayModel from '@/core/models/tracker/CharacterTrackerDisplayModel.ts';

type UserTrackerDisplayModel = {
  userId: string;
  pseudo: string;
  order: number;
  characters: CharacterTrackerDisplayModel[];
};

export default UserTrackerDisplayModel;
