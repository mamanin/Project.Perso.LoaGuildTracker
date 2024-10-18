import AdvancementOptionModel from '../models/tracker/AdvancementOptionModel.ts';
import AdvancementEnum from '../models/tracker/AdvancementEnum.ts';

const advancementOptions: AdvancementOptionModel[] = [
  {
    label: 'Prog',
    value: AdvancementEnum.PROG,
    color: '#bfe1f6'
  },
  {
    label: 'To Do',
    value: AdvancementEnum.TO_DO,
    color: '#e6cff2',
    withoutGateOption: true
  },
  {
    label: 'Done',
    value: AdvancementEnum.DONE,
    color: '#a6f1ab',
    withoutGateOption: true
  },
  {
    label: 'No',
    value: AdvancementEnum.NO,
    color: '#ececec',
    withoutModeOption: true
  },
  {
    label: 'Jailed',
    value: AdvancementEnum.JAILED,
    color: '#ffcfc9'
  }
];

export default advancementOptions;
