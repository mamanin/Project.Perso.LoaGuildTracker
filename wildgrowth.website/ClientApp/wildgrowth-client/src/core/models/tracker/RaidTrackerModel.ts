import AdvancementEnum from './AdvancementEnum.ts';

type RaidTrackerModel = {
  advancement: AdvancementEnum;
  mode?: string;
  gate?: string;
}

export default RaidTrackerModel;