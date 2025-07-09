import SelectOptionsModel from '../../models/common/SelectOptionsModel.ts';
import ClassModel from '../../models/config/ClassModel.ts';
import { createSelector } from '@reduxjs/toolkit';
import { RootState } from '../store.ts';
import TableColumnModel from '../../models/common/TableColumnModel.ts';
import CharacterTrackerDisplayModel from '../../models/tracker/CharacterTrackerDisplayModel.ts';
import { trackerPieSelectorBuilder } from '../../builders/trackerPieSelectorBuilder.ts';
import RaidModel from '../../models/config/RaidModel.ts';
import trackerTableConfig from "../../options/trackerTableOption.ts";
import CharacterTrackerOptionsModel from "../../models/tracker/CharacterTrackerOptionsModel.ts";

const getClassDetails = createSelector(
  [
    (state: { classes: ClassModel[], classType: string }) => state
  ],
  ({ classes, classType }): ClassModel | undefined =>
    classes
      .find(c => c.type === classType)
);

const getClassImage = createSelector(
  [
    (state: { classes: ClassModel[], classType: string }) => getClassDetails(state)
  ],
  (item): string =>
    item?.imageUrl ?? ''
);

const getClassIcon = createSelector(
  [
    (state: { classes: ClassModel[], classType: string }) => getClassDetails(state)
  ],
  (item): string =>
    item?.iconUrl ?? ''
);

const getClassesOptions = createSelector(
  [
    (state: { classes: ClassModel[] }) => state
  ],
  ({ classes }): SelectOptionsModel<string>[] =>
    classes
      .map((c) => ({
        label: c.label,
        value: c.type
      }))
      .sort((a, b) =>
        a.label.localeCompare(b.label))
);

const getRaidDetails = createSelector(
  [
    (state: { raids: RaidModel[], raidType: string }) => state
  ],
  ({ raids, raidType }): RaidModel | undefined =>
    raids
      .find(c => c.type === raidType)
);

const getTrackerRaidsColumns = createSelector(
  [
    (state: RootState) => state.configState.raids
  ],
  (raids): TableColumnModel<CharacterTrackerDisplayModel>[] =>
    raids
      .map((raid: RaidModel) =>
        new TableColumnModel(
          raid.type as keyof CharacterTrackerDisplayModel,
          raid.label,
          (cell, options) =>
            trackerPieSelectorBuilder.build(cell, options as CharacterTrackerOptionsModel, {}),
          {
            order: raid.order,
            ...trackerTableConfig.cell.tracker.style
          }))
      .sort((a, b) =>
        a._options.order - b._options.order)
);

export const configStateSelector = {
  getClassDetails,
  getClassImage,
  getClassIcon,
  getClassesOptions,
  getRaidDetails,
  getTrackerRaidsColumns
};
