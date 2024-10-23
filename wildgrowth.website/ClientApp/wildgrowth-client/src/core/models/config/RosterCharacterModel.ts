type RosterCharacterModel = {
  id: string;
  class: string;
  name: string;
  iLvl: string;
  raidTracker: {
    type: string;
    advancement?: number;
    mode?: string;
    gate?: number;
  }[];
}

export default RosterCharacterModel;