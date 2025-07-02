import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { configStateSelector } from "../../../core/stores/selectors/configStateSelector.ts";
import { rosterStateSelector } from "../../../core/stores/selectors/rosterStateSelector.ts";
import DataTable from "../../shared/DataTable.tsx";
import { startCol, trackerTableOption } from "../../../core/options/trackerTableOption.ts";
import { TableCell } from "@mui/material";

const RosterTracker = () => {
  const { isSelecting, raidsColumns, trackerData } = useRosterTracker();

  return trackerData && (
    <DataTable
      options={trackerTableOption(raidsColumns)}
      content={trackerData}
      hideOverflow={isSelecting}
      startHeaderCell={
        <TableCell
          sx={{
            ...startCol._options.cells
          }}/>
      }/>
  );
};

const useRosterTracker = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector(
    (state: RootState) => configStateSelector.getTrackerRaidsColumns(state));
  const trackerData = useSelector(
    (state: RootState) => rosterStateSelector.getTrackerData(state));

  return {
    isSelecting,
    raidsColumns,
    trackerData
  };
}

export default RosterTracker;
