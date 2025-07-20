import ProgressOptionModel from '../models/tracker/ProgressOptionModel.ts';
import ProgressEnum from '../models/tracker/ProgressEnum.ts';
import colorConfig from '../configs/colorConfig.ts';
import TrackerPieSelectorStepsEnum from "../models/tracker/TrackerPieSelectorStepsEnum.ts";

const trackerProgressOptions: ProgressOptionModel[] = [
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
    label: 'Done',
    value: ProgressEnum.DONE,
    color: colorConfig.tracker.done,
    labelColor: colorConfig.tracker.label.done,
    lastStep: TrackerPieSelectorStepsEnum.MODE
  },
  {
    label: 'No',
    value: ProgressEnum.NO,
    color: colorConfig.tracker.default,
    labelColor: colorConfig.tracker.label.default,
    lastStep: TrackerPieSelectorStepsEnum.PROGRESS
  },
  {
    label: 'Jailed',
    value: ProgressEnum.JAILED,
    color: colorConfig.tracker.jailed,
    labelColor: colorConfig.tracker.label.jailed,
    lastStep: TrackerPieSelectorStepsEnum.GATE
  }
];

export default trackerProgressOptions;
