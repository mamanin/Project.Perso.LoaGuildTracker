import AdvancementOptionModel from '../models/tracker/AdvancementOptionModel.ts';
import AdvancementEnum from '../models/tracker/AdvancementEnum.ts';
import colorConfig from '../configs/colorConfig.ts';

const advancementOptions: AdvancementOptionModel[] = [
  {
    label: 'Prog',
    value: AdvancementEnum.PROG,
    color: colorConfig.tracker.prog,
    labelColor: colorConfig.tracker.label.prog
  },
  {
    label: 'To Do',
    value: AdvancementEnum.TO_DO,
    color: colorConfig.tracker.todo,
    labelColor: colorConfig.tracker.label.todo,
    withoutGateOption: true
  },
  {
    label: 'Done',
    value: AdvancementEnum.DONE,
    color: colorConfig.tracker.done,
    labelColor: colorConfig.tracker.label.done,
    withoutGateOption: true
  },
  {
    label: 'No',
    value: AdvancementEnum.NO,
    color: colorConfig.tracker.default,
    labelColor: colorConfig.tracker.label.default,
    withoutModeOption: true
  },
  {
    label: 'Jailed',
    value: AdvancementEnum.JAILED,
    color: colorConfig.tracker.jailed,
    labelColor: colorConfig.tracker.label.jailed
  }
];

export default advancementOptions;
