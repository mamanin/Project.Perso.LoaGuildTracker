import AdvancementEnum from './AdvancementEnum.ts';

type TrackerItemModel = {
  type: string;
  advancement: AdvancementEnum;
  mode?: string;
  gate?: string;
}

export default TrackerItemModel;