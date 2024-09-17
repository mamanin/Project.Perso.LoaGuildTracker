import DataTable from '../../shared/DataTable.tsx';
import trackerTableOption from '../../../core/options/trackerTableOption.ts';

type TrackerTableProps = {
  // TODO : create a model
}

const TrackerTable = (props: TrackerTableProps) => {
  console.log(props);

  return (
    <>
      <DataTable
        options={trackerTableOption} />
    </>
  )
}

export default TrackerTable;