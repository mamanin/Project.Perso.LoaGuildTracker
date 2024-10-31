import RosterCharacterModel from '../models/config/RosterCharacterModel.ts';

const getRosterCharacters = () => {
  return JSON.parse(`[
    {
      "id": "id0",
      "class": "ReaperClass",
      "name": "Ekalypso",
      "iLvl": "1650.65",
      "tracker": [
        {
          "type": "ValtanBoss",
          "advancement": 2
        },
        {
          "type": "BrelshazaBoss",
          "advancement": 1,
          "mode": "Hard"
        },
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "Normal",
          "gate": 2
        }
      ]
    },
    {
      "id": "id1",
      "class": "SlayerClass",
      "name": "TestCharacter1",
      "iLvl": "1615",
      "tracker": [
        {
          "type": "ValtanBoss",
          "advancement": 4
        },
        {
          "type": "BrelshazaBoss",
          "advancement": 1,
          "mode": "Hard"
        },
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "Normal",
          "gate": 2
        }
      ]
    },
    {
      "id": "id2",
      "class": "BardClass",
      "name": "TestCharacter2",
      "iLvl": "1641",
      "tracker": [
        {
          "type": "BrelshazaBoss",
          "advancement": 1,
          "mode": "Hard"
        },
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "Normal",
          "gate": 2
        }
      ]
    },
    {
      "id": "id3",
      "class": "BerserkerClass",
      "name": "TestCharacter3",
      "iLvl": "1620",
      "tracker": [
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "Normal",
          "gate": 2
        }
      ]
    }
  ]`) as RosterCharacterModel[];
};


export const rosterService = {
  getRosterCharacters
};