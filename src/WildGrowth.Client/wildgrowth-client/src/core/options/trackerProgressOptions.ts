import colorConfig from '@/core/configs/colorConfig.ts';
import ProgressEnum from '@/core/models/tracker/ProgressEnum.ts';
import type ProgressOptionModel from '@/core/models/tracker/ProgressOptionModel.ts';
import TrackerPieSelectorStepsEnum from '@/core/models/tracker/TrackerPieSelectorStepsEnum.ts';

const trackerProgressOptions: ProgressOptionModel[] = [
  {
    color: colorConfig.tracker.prog,
    label: 'Prog',
    labelColor: colorConfig.tracker.label.prog,
    lastStep: TrackerPieSelectorStepsEnum.GATE,
    value: ProgressEnum.PROG,
  },
  {
    color: colorConfig.tracker.todo,
    label: 'To Do',
    labelColor: colorConfig.tracker.label.todo,
    lastStep: TrackerPieSelectorStepsEnum.MODE,
    value: ProgressEnum.TO_DO,
  },
  {
    color: colorConfig.tracker.done,
    label: 'Done',
    labelColor: colorConfig.tracker.label.done,
    lastStep: TrackerPieSelectorStepsEnum.MODE,
    value: ProgressEnum.DONE,
  },
  {
    color: colorConfig.tracker.default,
    label: 'No',
    labelColor: colorConfig.tracker.label.default,
    lastStep: TrackerPieSelectorStepsEnum.PROGRESS,
    value: ProgressEnum.NO,
  },
  {
    color: colorConfig.tracker.jailed,
    label: 'Jailed',
    labelColor: colorConfig.tracker.label.jailed,
    lastStep: TrackerPieSelectorStepsEnum.GATE,
    value: ProgressEnum.JAILED,
  },
];

export default trackerProgressOptions;
