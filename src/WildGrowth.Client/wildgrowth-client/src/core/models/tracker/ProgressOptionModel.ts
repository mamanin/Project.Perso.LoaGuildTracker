import type ProgressEnum from '@/core/models/tracker/ProgressEnum.ts';
import type TrackerPieSelectorStepsEnum from '@/core/models/tracker/TrackerPieSelectorStepsEnum.ts';

type ProgressOptionModel = {
  label: string;
  value: ProgressEnum;
  color: string;
  labelColor: string;
  lastStep: TrackerPieSelectorStepsEnum;
};

export default ProgressOptionModel;
