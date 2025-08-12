import DataTable from "@/components/shared/table/DataTable.tsx";
import getResetTrackerTableOption from "@/core/options/resetTrackerTableOptions.ts";
import { configStateSelector } from "@/core/stores/selectors/configStateSelector.ts";
import { trackerStateSelector } from "@/core/stores/selectors/trackerStateSelector.ts";
import { RootState } from "@/core/stores/store.ts";
import { useSelector } from "react-redux";

const ResetTrackerTable = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector(
    (state: RootState) => configStateSelector.getTrackerRaidsColumns(state));
  const trackerData = useSelector(
    (state: RootState) => trackerStateSelector.getResetTrackerData(state));

  return trackerData && (
    <DataTable
      options={getResetTrackerTableOption(raidsColumns)}
      content={trackerData}
      hideOverflow={isSelecting}/>
  );
};

export default ResetTrackerTable;
