import { createSelector } from '@reduxjs/toolkit';
import type TableContentModel from '@/core/models/common/table/TableContentModel.ts';
import type CharacterTrackerDisplayModel from '@/core/models/tracker/CharacterTrackerDisplayModel.ts';
import type CharacterTrackerOptionsModel from '@/core/models/tracker/CharacterTrackerOptionsModel.ts';
import type TrackerBodyTableItemModel from '@/core/models/tracker/TrackerBodyTableItemModel.ts';
import type { RootState } from '@/core/stores/store.ts';

const getRosterTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.trackers[0],
  ],
  (
    userTracker,
  ): TableContentModel<CharacterTrackerDisplayModel, never, CharacterTrackerOptionsModel>[] =>
    userTracker
      ? [
          {
            data: userTracker.characters,
            key: userTracker.userId,
            options: {
              isEditable: true,
              targetedTracker: 'character-tracker',
            },
          },
        ]
      : [],
);

const getResetTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.trackers[0],
  ],
  (
    userResetTracker,
  ): TableContentModel<CharacterTrackerDisplayModel, never, CharacterTrackerOptionsModel>[] =>
    userResetTracker
      ? [
          {
            data: userResetTracker.characters,
            key: userResetTracker.userId,
            options: {
              isEditable: true,
              targetedTracker: 'character-reset-tracker',
            },
          },
        ]
      : [],
);

const getGuildTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.trackers,
  ],
  (
    trackers,
  ): TableContentModel<
    CharacterTrackerDisplayModel,
    TrackerBodyTableItemModel,
    CharacterTrackerOptionsModel
  >[] =>
    trackers.map((item, index) => ({
      data: item.characters,
      key: item.userId,
      options: {
        isEditable: index === 0,
        targetedTracker: 'character-tracker',
      },
      start: {
        order: item.order,
        pseudo: item.pseudo,
        style: {},
      },
    })),
);

export const trackerStateSelector = {
  getGuildTrackerData,
  getResetTrackerData,
  getRosterTrackerData,
};
