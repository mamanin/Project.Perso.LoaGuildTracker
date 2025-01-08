import { useEffect, useState } from 'react';
import TrackerItemModel from '../../../core/models/tracker/TrackerItemModel.ts';
import AdvancementEnum from '../../../core/models/tracker/AdvancementEnum.ts';
import TrackerPieSelector from './TrackerPieSelector.tsx';
import TableCellModel from '../../../core/models/common/TableCellModel.ts';
import CharacterTrackerDisplayModel from '../../../core/models/tracker/CharacterTrackerDisplayModel.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import RaidModel from '../../../core/models/config/RaidModel.ts';
import { Box } from '@mui/material';

type TrackerPieSelectorManagerProps = {
  cell: TableCellModel<CharacterTrackerDisplayModel>;
};

const TrackerPieSelectorManager = (props: TrackerPieSelectorManagerProps) => {
  const { raids } = useSelector((state: RootState) => state.configState);
  const [trackerItem, setTrackerItem] = useState<TrackerItemModel>(
    props.cell.item.tracker.find(x => x.type == props.cell.key)
    ?? {
      type: props.cell.key,
      advancement: AdvancementEnum.NO
    });
  const [currentRaid, setCurrentRaid] = useState<RaidModel | undefined>(undefined);
  const [canRender, setCanRender] = useState<boolean>(false);

  useEffect(() => {
    setCurrentRaid(configStateSelector.getRaidDetails({ raids: raids, raidType: props.cell.key }));
    setCanRender(true);

    return () => setCanRender(false);
  }, [props.cell.key]);

  useEffect(() => {
    if (!canRender) return;

    // TODO: Save trackerItem to api
    console.log('trackerItem', trackerItem);
  }, [trackerItem]);

  return canRender && currentRaid && (
    <Box className={'w-full flex justify-center'}>
      <TrackerPieSelector
        raidDetails={currentRaid}
        trackerItem={trackerItem}
        saveChanges={setTrackerItem}/>
    </Box>
  );
};

export default TrackerPieSelectorManager;
