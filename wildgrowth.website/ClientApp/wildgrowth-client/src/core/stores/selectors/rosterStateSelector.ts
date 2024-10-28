import { createSelector } from '@reduxjs/toolkit';
import CharacterDetailsModel from '../../models/roster/CharacterDetailsModel.ts';
import { configStateSelector } from './configStateSelector.ts';
import { RootState } from '../store.ts';
import CharacterTrackerModel from '../../models/tracker/CharacterTrackerModel.ts';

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
      image: configStateSelector.getClassImage({ classes: classes, className: c.class }),
      icon: configStateSelector.getClassIcon({ classes: classes, className: c.class })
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
      classIcon: configStateSelector.getClassIcon({ classes: classes, className: c.class }),
      tracker: c.tracker
    }))
);

export const rosterStateSelector = {
  getRosterCharactersDetails,
  getCharacterTrackerDetails
}