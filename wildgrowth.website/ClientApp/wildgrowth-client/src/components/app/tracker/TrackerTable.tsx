import DataTable from '../../shared/DataTable.tsx';
import trackerTableOption from '../../../core/options/trackerTableOption.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { rosterStateSelector } from '../../../core/stores/selectors/rosterStateSelector.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';

type TrackerTableProps = {
  // TODO : create a model
}

const TrackerTable = (props: TrackerTableProps) => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const bossesColumns = useSelector((state: RootState) => configStateSelector.getTrackerBossesColumns(state));
  const rosterRaidDetails = useSelector((state: RootState) => rosterStateSelector.getCharacterTrackerDetails(state));

  console.log(props);

  return (
    <DataTable
      data={rosterRaidDetails}
      options={trackerTableOption(bossesColumns)}
      hideOverflow={isSelecting.payload}/>
  );
};

export default TrackerTable;