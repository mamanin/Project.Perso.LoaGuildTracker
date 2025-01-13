import CharacterTrackerDisplayModel from "./CharacterTrackerDisplayModel.ts";

type UserTrackerDisplayModel = {
  userId: string;
  pseudo: string;
  order: number;
  characters: CharacterTrackerDisplayModel[];
}

export default UserTrackerDisplayModel;
