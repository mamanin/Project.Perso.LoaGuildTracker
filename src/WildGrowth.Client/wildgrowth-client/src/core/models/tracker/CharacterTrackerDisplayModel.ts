import CharacterTrackerModel from "./CharacterTrackerModel.ts";

type CharacterTrackerDisplayModel = CharacterTrackerModel & {
  icon: string;
}

export default CharacterTrackerDisplayModel;
