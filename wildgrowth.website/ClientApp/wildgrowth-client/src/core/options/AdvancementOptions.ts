import AdvancementOptionModel from '../models/tracker/AdvancementOptionModel.ts';
import AdvancementEnum from '../models/tracker/AdvancementEnum.ts';

const advancementOptions: Array<AdvancementOptionModel> = [
  {
    label: 'Prog',
    value: AdvancementEnum.PROG,
    color: '#bfe1f6',
    isAdvanced: true
  },
  {
    label: 'To do',
    value: AdvancementEnum.TO_DO,
    color: '#e6cff2',
  },
  {
    label: 'Done',
    value: AdvancementEnum.DONE,
    color: '#a6f1ab',
  },
  {
    label: 'No',
    value: AdvancementEnum.NO,
    color: '#ececec',
    isIgnored: true
  },
  {
    label: 'Jailed',
    value: AdvancementEnum.JAILED,
    color: '#ffcfc9',
    isAdvanced: true
  }
];

export default advancementOptions;
