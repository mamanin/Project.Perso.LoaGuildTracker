import { Box } from '@mui/material';
import { useEffect, useState } from 'react';
import { useSelector } from 'react-redux';
import TrackerChip from '@/components/app/tracker/TrackerChip.tsx';
import useUpdateCharacterTracker from '@/core/hooks/app/character/updateCharacterTrackerHook.ts';
import type TableCellModel from '@/core/models/common/table/TableCellModel.ts';
import type RaidModel from '@/core/models/config/RaidModel.ts';
import type CharacterTrackerDisplayModel from '@/core/models/tracker/CharacterTrackerDisplayModel.ts';
import type CharacterTrackerOptionsModel from '@/core/models/tracker/CharacterTrackerOptionsModel.ts';
import ProgressEnum from '@/core/models/tracker/ProgressEnum.ts';
import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import type { RootState } from '@/core/stores/store.ts';

type TrackerPieSelectorManagerProps = {
  cell: TableCellModel<CharacterTrackerDisplayModel>;
  options: CharacterTrackerOptionsModel;
};

const TrackerPieSelectorManager = (props: TrackerPieSelectorManagerProps) => {
  const { currentRaid } = useCurrentRaidManager(props.cell);
  const { trackerItem, update } = useTrackerItemManager(props.cell, props.options);

  return (
    trackerItem
    && currentRaid && (
      <Box className={'flex w-full justify-center'}>
        <TrackerChip
          options={props.options}
          raidDetails={currentRaid}
          saveChanges={update}
          trackerItem={trackerItem}
        />
      </Box>
    )
  );
};

const useCurrentRaidManager = (cell: TableCellModel<CharacterTrackerDisplayModel>) => {
  const { raids } = useSelector((state: RootState) => state.configState);
  const [currentRaid, setCurrentRaid] = useState<RaidModel | undefined>(undefined);

  useEffect(() => {
    setCurrentRaid(configStateSelector.getRaidDetails({ raids: raids, raidType: cell.key }));

    return () => setCurrentRaid(undefined);
  }, [cell.key, raids]);

  return { currentRaid };
};

const useTrackerItemManager = (
  cell: TableCellModel<CharacterTrackerDisplayModel>,
  options: CharacterTrackerOptionsModel,
) => {
  const [trackerItem, setTrackerItem] = useState<TrackerItemModel | undefined>(undefined);
  const { update } = useUpdateCharacterTracker(cell.item.id, options.targetedTracker);

  useEffect(() => {
    setTrackerItem(
      cell.item.tracker.find(x => x.raidType === cell.key) ?? {
        progress: ProgressEnum.NO,
        raidType: cell.key,
      },
    );
  }, [cell.item, cell.key]);

  return { trackerItem, update };
};

export default TrackerPieSelectorManager;
