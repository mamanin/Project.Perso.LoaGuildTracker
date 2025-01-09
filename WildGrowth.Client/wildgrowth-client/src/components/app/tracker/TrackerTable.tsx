import DataTable from '../../shared/DataTable.tsx';
import trackerTableOption, { startCol } from '../../../core/options/trackerTableOption.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import { trackerStateSelector } from "../../../core/stores/selectors/trackerStateSelector.ts";
import { TableCell } from "@mui/material";
import { useEffect } from "react";

const TrackerTable = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector((state: RootState) => configStateSelector.getTrackerRaidsColumns(state));
  const trackerData = useSelector((state: RootState) => trackerStateSelector.getTrackerData(state));

  useEffect(() => {
    console.log("TrackerTable rendered");
    console.log(trackerData);
  }, []);

  return trackerData && (
    <DataTable
      options={trackerTableOption(raidsColumns)}
      content={trackerData}
      hideOverflow={isSelecting}
      startCell={
        (bodyItem, bodyDataLength) => (
          <TableCell rowSpan={bodyDataLength + 1} sx={{ backgroundColor: `#${112233 * bodyDataLength}` }}>
            {
              startCol._layoutBuilder({
                key: startCol._key,
                item: bodyItem
              })
            }
          </TableCell>
        )
      }/>
  );
};

export default TrackerTable;
