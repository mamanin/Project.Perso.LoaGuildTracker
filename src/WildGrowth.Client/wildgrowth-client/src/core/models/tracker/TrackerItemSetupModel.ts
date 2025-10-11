import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';

type TrackerItemSetupModel = TrackerItemModel & {
  hasChanged: boolean;
};

export default TrackerItemSetupModel;

export const resetTrackerItemSetupModel = {
  gate: undefined,
  hasChanged: false,
  mode: undefined,
  progress: undefined,
};
