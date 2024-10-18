import AdvancementEnum from './AdvancementEnum.ts';

type AdvancementOptionModel = {
  label: string;
  value: AdvancementEnum;
  color: string;
  withoutGateOption?: boolean;
  withoutModeOption?: boolean;
}

export default AdvancementOptionModel;