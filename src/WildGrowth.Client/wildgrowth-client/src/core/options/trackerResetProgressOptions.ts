import ProgressOptionModel from "../models/tracker/ProgressOptionModel.ts";
import ProgressEnum from "../models/tracker/ProgressEnum.ts";
import colorConfig from "../configs/colorConfig.ts";
import TrackerPieSelectorStepsEnum from "../models/tracker/TrackerPieSelectorStepsEnum.ts";

const trackerResetProgressOptions: ProgressOptionModel[] = [
  {
    label: 'Prog',
    value: ProgressEnum.PROG,
    color: colorConfig.tracker.prog,
    labelColor: colorConfig.tracker.label.prog,
    lastStep: TrackerPieSelectorStepsEnum.GATE
  },
  {
    label: 'To Do',
    value: ProgressEnum.TO_DO,
    color: colorConfig.tracker.todo,
    labelColor: colorConfig.tracker.label.todo,
    lastStep: TrackerPieSelectorStepsEnum.MODE
  },
  {
    label: 'No',
    value: ProgressEnum.NO,
    color: colorConfig.tracker.default,
    labelColor: colorConfig.tracker.label.default,
    lastStep: TrackerPieSelectorStepsEnum.PROGRESS
  }
];

export default trackerResetProgressOptions;
