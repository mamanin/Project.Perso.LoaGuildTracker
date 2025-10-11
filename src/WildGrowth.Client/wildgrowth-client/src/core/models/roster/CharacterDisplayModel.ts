import type CharacterModel from '@/core/models/roster/CharacterModel.ts';

type CharacterDisplayModel = CharacterModel & {
  image?: string;
  icon?: string;
};

export default CharacterDisplayModel;
