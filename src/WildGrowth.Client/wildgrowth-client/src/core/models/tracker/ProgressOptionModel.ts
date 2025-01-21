import ProgressEnum from './ProgressEnum.ts';
import TrackerPieSelectorStepsEnum from "./TrackerPieSelectorStepsEnum.ts";

type ProgressOptionModel = {
  label: string;
  value: ProgressEnum;
  color: string;
  labelColor: string;
  lastStep: TrackerPieSelectorStepsEnum;
}

export default ProgressOptionModel;
