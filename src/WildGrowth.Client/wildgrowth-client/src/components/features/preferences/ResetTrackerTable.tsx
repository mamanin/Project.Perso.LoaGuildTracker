import DataTable from "../../shared/DataTable.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { configStateSelector } from "../../../core/stores/selectors/configStateSelector.ts";
import { trackerStateSelector } from "../../../core/stores/selectors/trackerStateSelector.ts";
import getResetTrackerTableOption from "../../../core/options/resetTrackerTableOptions.ts";

const ResetTrackerTable = () => {
  const { isSelecting, raidsColumns, trackerData } = useResetTrackerTable();

  return trackerData && (
    <DataTable
      options={getResetTrackerTableOption(raidsColumns)}
      content={trackerData}
      hideOverflow={isSelecting}/>
  );
};

const useResetTrackerTable = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector(
    (state: RootState) => configStateSelector.getTrackerRaidsColumns(state));
  const trackerData = useSelector(
    (state: RootState) => trackerStateSelector.getResetTrackerData(state));

  return {
    isSelecting,
    raidsColumns,
    trackerData
  };
};

export default ResetTrackerTable;
