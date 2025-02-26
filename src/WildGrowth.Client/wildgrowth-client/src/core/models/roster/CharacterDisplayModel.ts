import CharacterModel from "./CharacterModel.ts";

type CharacterDisplayModel = CharacterModel & {
  image?: string;
  icon?: string;
}

export default CharacterDisplayModel;
