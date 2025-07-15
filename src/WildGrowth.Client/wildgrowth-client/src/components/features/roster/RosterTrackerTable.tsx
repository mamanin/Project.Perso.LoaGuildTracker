import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { configStateSelector } from "../../../core/stores/selectors/configStateSelector.ts";
import { trackerStateSelector } from "../../../core/stores/selectors/trackerStateSelector.ts";
import DataTable from "../../shared/DataTable.tsx";
import getRosterTrackerTableOption from "../../../core/options/rosterTrackerTableOptions.ts";

const RosterTrackerTable = () => {
  const { isSelecting, raidsColumns, trackerData } = useRosterTracker();

  return trackerData && (
    <DataTable
      options={getRosterTrackerTableOption(raidsColumns)}
      content={trackerData}
      hideOverflow={isSelecting}/>
  );
};

const useRosterTracker = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector(
    (state: RootState) => configStateSelector.getTrackerRaidsColumns(state));
  const trackerData = useSelector(
    (state: RootState) => trackerStateSelector.getRosterTrackerData(state));

  return {
    isSelecting,
    raidsColumns,
    trackerData
  };
};

export default RosterTrackerTable;
