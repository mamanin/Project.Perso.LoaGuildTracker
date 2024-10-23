import ClassModel from '../../models/config/ClassModel.ts';
import { createSelector } from '@reduxjs/toolkit';
import RosterCharacterModel from '../../models/config/RosterCharacterModel.ts';
import CharacterDetailsModel from '../../models/roster/CharacterDetailsModel.ts';
import { configStateUtil } from './configStateUtil.ts';

const getRosterCharacters = createSelector(
  [(state: { classes: ClassModel[], rosterCharacters: RosterCharacterModel[] }) => state],
  ({ classes, rosterCharacters }) : CharacterDetailsModel[] =>
    rosterCharacters.map(c => ({
      id: c.id,
      class: c.class,
      name: c.name,
      iLvl: c.iLvl,
      image: configStateUtil.getClassDetails({ classes: classes, className: c.class })?.imageUrl,
      icon: configStateUtil.getClassDetails({ classes: classes, className: c.class })?.iconUrl
    }))
);

export const rosterStateUtil = {
  getRosterCharacters
}