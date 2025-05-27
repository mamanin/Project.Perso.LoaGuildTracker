import { useCallback, useEffect, useState } from 'react';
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
import TrackerChip from "./TrackerChip.tsx";

type TrackerPieSelectorManagerProps = {
  cell: TableCellModel<CharacterTrackerDisplayModel>;
  options: CharacterTrackerOptionsModel;
};

const TrackerPieSelectorManager = (props: TrackerPieSelectorManagerProps) => {
  const { currentRaid } = useCurrentRaidManager(props.cell);
  const { trackerItem, setUserCharacterTrackerItem } = useTrackerItemManager(props.cell);

  return trackerItem && currentRaid && (
    <Box className={'w-full flex justify-center'}>
      <TrackerChip
        isEditable={props.options.isEditable}
        raidDetails={currentRaid}
        trackerItem={trackerItem}
        saveChanges={setUserCharacterTrackerItem}/>
    </Box>
  );
};

const useCurrentRaidManager = (cell: TableCellModel<CharacterTrackerDisplayModel>) => {
  const { raids } = useSelector((state: RootState) => state.configState);
  const [currentRaid, setCurrentRaid] = useState<RaidModel | undefined>(undefined);

  useEffect(() => {
    setCurrentRaid(configStateSelector.getRaidDetails({ raids: raids, raidType: cell.key }));

    return () => setCurrentRaid(undefined);
  }, [cell.key, raids]);

  return {
    currentRaid
  };
};

const useTrackerItemManager = (cell: TableCellModel<CharacterTrackerDisplayModel>) => {
  const [trackerItem, setTrackerItem] = useState<TrackerItemModel | undefined>(undefined);

  useEffect(() => {
    setTrackerItem(
      cell.item.tracker.find(x => x.raidType == cell.key)
      ?? {
        raidType: cell.key,
        progress: ProgressEnum.NO
      });
  }, [cell.item, cell.key]);

  const setUserCharacterTrackerItem = useCallback(
    (trackerItem: TrackerItemModel) => characterService.updateCharacterTracker(cell.item.id, trackerItem),
    [cell.item.id]
  );

  return {
    trackerItem,
    setUserCharacterTrackerItem
  };
};

export default TrackerPieSelectorManager;
