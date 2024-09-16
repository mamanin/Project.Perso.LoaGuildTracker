import AdvancementEnum from './AdvancementEnum.ts';

type AdvancementOptionModel = {
  label: string;
  value: AdvancementEnum;
  color: string;
  isStopped?: boolean;
  isIgnored?: boolean;
}

export default AdvancementOptionModel;