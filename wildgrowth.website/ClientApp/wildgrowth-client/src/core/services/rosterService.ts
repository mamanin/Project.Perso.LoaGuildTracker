import RosterCharacterModel from '../models/config/RosterCharacterModel.ts';

const getRosterCharacters = () => {
  return JSON.parse(`[
    {
      "id": "id0",
      "class": "ReaperClass",
      "name": "Ekalypso",
      "iLvl": "1650",
      "raidTracker": [
        {
          "type": "ValtanBoss",
          "advancement": 4
        },
        {
          "type": "BrelshazaBoss",
          "advancement": 1,
          "mode": "HM"
        },
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "NM",
          "gate": 2
        }
      ]
    },
    {
      "id": "id1",
      "class": "SlayerClass",
      "name": "TestCharacter1",
      "iLvl": "1615",
      "raidTracker": [
        {
          "type": "ValtanBoss",
          "advancement": 4
        },
        {
          "type": "BrelshazaBoss",
          "advancement": 1,
          "mode": "HM"
        },
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "NM",
          "gate": 2
        }
      ]
    },
    {
      "id": "id2",
      "class": "BardClass",
      "name": "TestCharacter2",
      "iLvl": "1641",
      "raidTracker": [
        {
          "type": "ValtanBoss",
          "advancement": 4
        },
        {
          "type": "BrelshazaBoss",
          "advancement": 1,
          "mode": "HM"
        },
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "NM",
          "gate": 2
        }
      ]
    },
    {
      "id": "id3",
      "class": "BerserkerClass",
      "name": "TestCharacter3",
      "iLvl": "1620",
      "raidTracker": [
        {
          "type": "ValtanBoss",
          "advancement": 4
        },
        {
          "type": "BrelshazaBoss",
          "advancement": 1,
          "mode": "HM"
        },
        {
          "type": "AkkanBoss",
          "advancement": 3,
          "mode": "NM",
          "gate": 2
        }
      ]
    }
  ]`) as RosterCharacterModel[];
}


export const rosterService = {
  getRosterCharacters
}