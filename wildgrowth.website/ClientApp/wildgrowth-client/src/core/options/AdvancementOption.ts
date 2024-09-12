import AdvancementOptionModel from '../models/tracker/AdvancementOptionModel.ts';
import AdvancementEnum from '../models/tracker/AdvancementEnum.ts';

const AdvancementOption: Array<AdvancementOptionModel> = [
  {
    label: 'Solo',
    value: AdvancementEnum.SOLO,
    color: '#FFF',
  },
  {
    label: 'Prog',
    value: AdvancementEnum.PROG,
    color: '#FFF',
  },
  {
    label: 'To do',
    value: AdvancementEnum.TO_DO,
    color: '#FFF',
  },
  {
    label: 'Done',
    value: AdvancementEnum.DONE,
    color: '#FFF',
  },
  {
    label: 'Jailed',
    value: AdvancementEnum.JAILED,
    color: '#FFF',
  },
  {
    label: 'No',
    value: AdvancementEnum.NO,
    color: '#FFF',
  }
];

export default AdvancementOption;
