import AdvancementEnum from './AdvancementEnum.ts';

type AdvancementOptionModel = {
  label: string;
  value: AdvancementEnum;
  color: string;
  isAdvanced?: boolean;
  isIgnored?: boolean;
}

export default AdvancementOptionModel;