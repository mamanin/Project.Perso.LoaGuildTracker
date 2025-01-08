import DataTable from '../../shared/DataTable.tsx';
import trackerTableOption from '../../../core/options/trackerTableOption.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';

type TrackerTableProps = {
  // TODO : create a model
}

const TrackerTable = (props: TrackerTableProps) => {
  const { isSelecting, userTracker, guildMemberTrackers } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector((state: RootState) => configStateSelector.getTrackerRaidsColumns(state));

  console.log(userTracker);
  console.log(props);

  // TODO: optimize update

  return userTracker && guildMemberTrackers && (
    <>
      <DataTable
        key={userTracker.userId}
        data={userTracker.characters}
        options={trackerTableOption(raidsColumns)}
        hideOverflow={isSelecting}/>

      {
        guildMemberTrackers.map((guildMemberTracker) => (
          <DataTable
            key={guildMemberTracker.userId}
            data={guildMemberTracker.characters}
            options={trackerTableOption(raidsColumns)}
            hideOverflow={isSelecting}/>
        ))
      }
    </>
  );
};

export default TrackerTable;
