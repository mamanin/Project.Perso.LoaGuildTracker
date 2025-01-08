import CharacterTrackerModel from "./CharacterTrackerModel.ts";

type UserTrackerModel = {
  userId: string;
  pseudo: string;
  order: number;
  characters: CharacterTrackerModel[];
}

export default UserTrackerModel;
