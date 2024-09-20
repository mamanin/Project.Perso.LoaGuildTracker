import DataTable from '../../shared/DataTable.tsx';
import trackerTableOption from '../../../core/options/trackerTableOption.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';

type TrackerTableProps = {
  // TODO : create a model
}

const TrackerTable = (props: TrackerTableProps) => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  console.log(props);

  return (
    <>
      <DataTable
        data={['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j']}
        options={trackerTableOption}
        hideOverflow={isSelecting.payload}/>
    </>
  );
};

export default TrackerTable;