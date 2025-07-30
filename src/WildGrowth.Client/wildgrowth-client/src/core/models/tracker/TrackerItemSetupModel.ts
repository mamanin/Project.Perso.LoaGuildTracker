import TrackerItemModel from "@/core/models/tracker/TrackerItemModel.ts";

type TrackerItemSetupModel = TrackerItemModel & {
  hasChanged: boolean;
}

export default TrackerItemSetupModel;

export const resetTrackerItemSetupModel = {
  progress: undefined,
  mode: undefined,
  gate: undefined,
  hasChanged: false
};
