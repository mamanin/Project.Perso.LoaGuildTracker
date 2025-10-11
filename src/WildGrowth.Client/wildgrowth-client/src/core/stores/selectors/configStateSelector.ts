import { createSelector } from '@reduxjs/toolkit';
import { trackerPieSelectorBuilder } from '@/core/builders/trackerPieSelectorBuilder.ts';
import tableConfig from '@/core/configs/tableConfig.ts';
import type SelectOptionsModel from '@/core/models/common/SelectOptionsModel';
import TableColumnModel from '@/core/models/common/table/TableColumnModel.ts';
import type ClassModel from '@/core/models/config/ClassModel';
import type RaidModel from '@/core/models/config/RaidModel';
import type CharacterTrackerDisplayModel from '@/core/models/tracker/CharacterTrackerDisplayModel';
import type CharacterTrackerOptionsModel from '@/core/models/tracker/CharacterTrackerOptionsModel.ts';
import type { RootState } from '@/core/stores/store.ts';

const getClassDetails = createSelector(
  [
    (state: { classes: ClassModel[]; classType: string }) => state,
  ],
  ({ classes, classType }): ClassModel | undefined => classes.find(c => c.type === classType),
);

const getClassImage = createSelector(
  [
    (state: { classes: ClassModel[]; classType: string }) => getClassDetails(state),
  ],
  (item): string => item?.imageUrl ?? '',
);

const getClassIcon = createSelector(
  [
    (state: { classes: ClassModel[]; classType: string }) => getClassDetails(state),
  ],
  (item): string => item?.iconUrl ?? '',
);

const getClassesOptions = createSelector(
  [
    (state: { classes: ClassModel[] }) => state,
  ],
  ({ classes }): SelectOptionsModel<string>[] =>
    classes
      .map(c => ({
        label: c.label,
        value: c.type,
      }))
      .sort((a, b) => a.label.localeCompare(b.label)),
);

const getRaidDetails = createSelector(
  [
    (state: { raids: RaidModel[]; raidType: string }) => state,
  ],
  ({ raids, raidType }): RaidModel | undefined => raids.find(c => c.type === raidType),
);

const getTrackerRaidsColumns = createSelector(
  [
    (state: RootState) => state.configState.raids,
  ],
  (raids): TableColumnModel<CharacterTrackerDisplayModel>[] =>
    raids
      .map(
        (raid: RaidModel) =>
          new TableColumnModel(
            raid.type as keyof CharacterTrackerDisplayModel,
            raid.label,
            (cell, options) =>
              trackerPieSelectorBuilder.build(cell, options as CharacterTrackerOptionsModel, {}),
            {
              order: raid.order,
              ...tableConfig.cell['tracker-default'].style,
            },
          ),
      )
      .sort((a, b) => a._options.order - b._options.order),
);

export const configStateSelector = {
  getClassDetails,
  getClassesOptions,
  getClassIcon,
  getClassImage,
  getRaidDetails,
  getTrackerRaidsColumns,
};
