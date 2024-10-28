import { createSelector } from '@reduxjs/toolkit';
import CharacterDetailsModel from '../../models/roster/CharacterDetailsModel.ts';
import { configStateSelector } from './configStateSelector.ts';
import { RootState } from '../store.ts';
import CharacterTrackerModel from '../../models/tracker/CharacterTrackerModel.ts';
import RosterCharacterModel from '../../models/config/RosterCharacterModel.ts';

const getRosterCharactersDetails = createSelector(
  [
    (state: RootState) => state.configState.classes,
    (state: RootState) => state.rosterState.rosterCharacters
  ],
  (classes, rosterCharacters) : CharacterDetailsModel[] =>
    rosterCharacters.map(c => ({
      id: c.id,
      class: c.class,
      name: c.name,
      iLvl: c.iLvl,
      image: configStateSelector.getClassDetails({ classes: classes, className: c.class })?.imageUrl ?? "",
      icon: configStateSelector.getClassDetails({ classes: classes, className: c.class })?.iconUrl ?? ""
    }))
);

const getCharacterTrackerDetails = createSelector(
  [
    (state: RootState) => state.configState.classes,
    (state: RootState) => state.rosterState.rosterCharacters
  ],
  (classes, rosterCharacters) : CharacterTrackerModel[] =>
    rosterCharacters.map(c => ({
      id: c.id,
      name: c.name,
      iLvl: c.iLvl,
      classIcon: configStateSelector.getClassDetails({ classes: classes, className: c.class })?.iconUrl ?? "",
      tracker: c.tracker
    }))
);

export const rosterStateSelector = {
  getRosterCharactersDetails,
  getCharacterTrackerDetails
}