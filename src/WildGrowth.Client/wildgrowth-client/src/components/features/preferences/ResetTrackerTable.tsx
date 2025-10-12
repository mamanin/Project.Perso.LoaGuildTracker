import { useSelector } from 'react-redux';
import DataTable from '@/components/shared/table/DataTable.tsx';
import getResetTrackerTableOption from '@/core/options/resetTrackerTableOptions.ts';
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import { trackerStateSelector } from '@/core/stores/selectors/trackerStateSelector.ts';
import type { RootState } from '@/core/stores/store.ts';

const ResetTrackerTable = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector((state: RootState) =>
    configStateSelector.getTrackerRaidsColumns(state),
  );
  const trackerData = useSelector((state: RootState) =>
    trackerStateSelector.getResetTrackerData(state),
  );

  return (
    trackerData && (
      <DataTable
        content={trackerData}
        hideOverflow={isSelecting}
        options={getResetTrackerTableOption(raidsColumns)}
      />
    )
  );
};

export default ResetTrackerTable;
