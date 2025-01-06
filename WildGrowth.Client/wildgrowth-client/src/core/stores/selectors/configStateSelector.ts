import SelectOptionsModel from '../../models/common/SelectOptionsModel.ts';
import ClassModel from '../../models/config/ClassModel.ts';
import { createSelector } from '@reduxjs/toolkit';
import { RootState } from '../store.ts';
import TableColumnModel from '../../models/common/TableColumnModel.ts';
import CharacterTrackerModel from '../../models/tracker/CharacterTrackerModel.ts';
import { trackerPieSelectorBuilder } from '../../builders/trackerPieSelectorBuilder.ts';
import BossModel from '../../models/config/BossModel.ts';
import tableConfig from '../../configs/tableConfig.ts';

const getClassDetails = createSelector(
  [(state: { classes: ClassModel[], classType: string }) => state],
  ({ classes, classType }): ClassModel | undefined =>
    classes
      .find(c => c.type === classType));

const getClassImage = createSelector(
  [(state: { classes: ClassModel[], classType: string }) => getClassDetails(state)],
  (item): string =>
    item?.imageUrl ?? '');

const getClassIcon = createSelector(
  [(state: { classes: ClassModel[], classType: string }) => getClassDetails(state)],
  (item): string =>
    item?.iconUrl ?? '');

const getClassesOptions = createSelector(
  [(state: { classes: ClassModel[] }) => state],
  ({ classes }): SelectOptionsModel<string>[] =>
    classes
      .map((c) => ({
        label: c.label,
        value: c.type
      }))
      .sort((a, b) =>
        a.label.localeCompare(b.label))
);

const getBossDetails = createSelector(
  [(state: { bosses: BossModel[], bossType: string }) => state],
  ({ bosses, bossType }): BossModel | undefined =>
    bosses
      .find(c => c.type === bossType));

const getTrackerBossesColumns = createSelector(
  [(state: RootState) => state.configState.bosses],
  (bosses): TableColumnModel<CharacterTrackerModel>[] =>
    bosses
      .map((boss: BossModel) =>
        new TableColumnModel(
          boss.type,
          boss.label,
          trackerPieSelectorBuilder.build,
          {
            order: boss.order,
            ...tableConfig.cell.tracker.style
          }))
      .sort((a, b) =>
        a._options.order - b._options.order)
);

export const configStateSelector = {
  getClassDetails,
  getClassImage,
  getClassIcon,
  getClassesOptions,
  getBossDetails,
  getTrackerBossesColumns
};
