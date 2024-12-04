import { useEffect, useState } from 'react';
import TrackerItemModel from '../../../core/models/tracker/TrackerItemModel.ts';
import AdvancementEnum from '../../../core/models/tracker/AdvancementEnum.ts';
import TrackerPieSelector from './TrackerPieSelector.tsx';
import TableCellModel from '../../../core/models/common/TableCellModel.ts';
import CharacterTrackerModel from '../../../core/models/tracker/CharacterTrackerModel.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import BossModel from '../../../core/models/config/BossModel.ts';
import { Box } from '@mui/material';

type TrackerPieSelectorManagerProps = {
  cell: TableCellModel<CharacterTrackerModel>;
};

const TrackerPieSelectorManager = (props: TrackerPieSelectorManagerProps) => {
  const { bosses } = useSelector((state: RootState) => state.configState);
  const [trackerItem, setTrackerItem] = useState<TrackerItemModel>(
    props.cell.item.tracker.find(x => x.type == props.cell.key)
    ?? {
      type: props.cell.key,
      advancement: AdvancementEnum.NO
    });
  const [currentBoss, setCurrentBoss] = useState<BossModel | undefined>(undefined);

  useEffect(() => {
    setCurrentBoss(configStateSelector.getBossDetails({ bosses: bosses, bossType: props.cell.key }));
  }, [props.cell.key]);

  return currentBoss && (
    <Box className={'w-full flex justify-center'}>
      <TrackerPieSelector
        raidDetails={currentBoss}
        trackerItem={trackerItem}
        saveChanges={setTrackerItem}/>
    </Box>
  );
};

export default TrackerPieSelectorManager;