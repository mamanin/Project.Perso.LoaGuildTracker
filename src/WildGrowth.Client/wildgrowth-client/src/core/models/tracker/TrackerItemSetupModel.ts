import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';

type TrackerItemSetupModel = TrackerItemModel & {
  hasChanged: boolean;
};

export default TrackerItemSetupModel;

export const initialTrackerItemSetupModel = {
  gate: undefined,
  hasChanged: false,
  mode: undefined,
  progress: undefined,
};
