import { createSelector } from '@reduxjs/toolkit';
import CharacterDetailsModel from '../../models/roster/CharacterDetailsModel.ts';
import { configStateSelector } from './configStateSelector.ts';
import { RootState } from '../store.ts';

const getRosterCharacters = createSelector(
  [
    (state: RootState) => state.configState.classes,
    (state: RootState) => state.rosterState.rosterCharacters
  ],
  ([classes, rosterCharacters]) : CharacterDetailsModel[] =>
    rosterCharacters.map(c => ({
      id: c.id,
      class: c.class,
      name: c.name,
      iLvl: c.iLvl,
      image: configStateSelector.getClassDetails({ classes: classes, className: c.class })?.imageUrl ?? "",
      icon: configStateSelector.getClassDetails({ classes: classes, className: c.class })?.iconUrl ?? ""
    }))
);

export const rosterStateSelector = {
  getRosterCharacters
}