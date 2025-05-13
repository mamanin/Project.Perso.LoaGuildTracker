import { useEffect, useState } from 'react';
import TrackerItemModel from '../../../core/models/tracker/TrackerItemModel.ts';
import ProgressEnum from '../../../core/models/tracker/ProgressEnum.ts';
import TableCellModel from '../../../core/models/common/TableCellModel.ts';
import CharacterTrackerDisplayModel from '../../../core/models/tracker/CharacterTrackerDisplayModel.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import RaidModel from '../../../core/models/config/RaidModel.ts';
import { Box } from '@mui/material';
import { characterService } from "../../../core/services/characterService.ts";
import CharacterTrackerOptionsModel from "../../../core/models/tracker/CharacterTrackerOptionsModel.ts";
import TrackerLabel from "./TrackerLabel.tsx";

type TrackerPieSelectorManagerProps = {
  cell: TableCellModel<CharacterTrackerDisplayModel>;
  options: CharacterTrackerOptionsModel;
};

// TODO: refacto to hook patern
const TrackerPieSelectorManager = (props: TrackerPieSelectorManagerProps) => {
  const { raids } = useSelector((state: RootState) => state.configState);
  const [trackerItem, setTrackerItem] = useState<TrackerItemModel | undefined>(undefined);
  const [currentRaid, setCurrentRaid] = useState<RaidModel | undefined>(undefined);

  useEffect(() => {
    setCurrentRaid(configStateSelector.getRaidDetails({ raids: raids, raidType: props.cell.key }));

    return () => setCurrentRaid(undefined);
  }, [props.cell.key]);

  useEffect(() => {
    setTrackerItem(
      props.cell.item.tracker.find(x => x.raidType == props.cell.key)
      ?? {
        raidType: props.cell.key,
        progress: ProgressEnum.NO
      });
  }, [props.cell.item]);

  const setUserCharacterTrackerItem = (trackerItem: TrackerItemModel) =>
    characterService.updateCharacterTracker(props.cell.item.id, trackerItem);

  return currentRaid && trackerItem && (
    <Box className={'w-full flex justify-center'}>
      <TrackerLabel
        isEditable={props.options.isEditable}
        raidDetails={currentRaid}
        trackerItem={trackerItem}
        saveChanges={setUserCharacterTrackerItem}/>
    </Box>
  );
};

export default TrackerPieSelectorManager;
