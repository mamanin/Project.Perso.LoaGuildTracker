import RosterCharacterModel from "../config/RosterCharacterModel";

type GuildTrackerModel = {
  userId: string;
  pseudo: string;
  order: number;
  characters: RosterCharacterModel[];
}

export default GuildTrackerModel;
