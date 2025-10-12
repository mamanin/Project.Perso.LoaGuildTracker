import type ProgressEnum from '@/core/models/tracker/ProgressEnum.ts';

type TrackerItemModel = {
  raidType: string;
  progress?: ProgressEnum;
  mode?: string;
  gate?: number;
};

export default TrackerItemModel;
