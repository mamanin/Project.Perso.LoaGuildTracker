import AdvancementEnum from './AdvancementEnum.ts';

type TrackerItemModel = {
  advancement: AdvancementEnum;
  mode?: string;
  gate?: string;
}

export default TrackerItemModel;