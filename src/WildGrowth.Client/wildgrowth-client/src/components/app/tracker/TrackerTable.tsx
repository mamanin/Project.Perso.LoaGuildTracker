import DataTable from '../../shared/DataTable.tsx';
import { startCol, trackerTableOption } from '../../../core/options/trackerTableOption.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import { trackerStateSelector } from "../../../core/stores/selectors/trackerStateSelector.ts";
import { TableCell, Theme } from "@mui/material";
import { useEffect } from "react";
import { SxProps } from "@mui/system";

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
      startHeaderCell={
        <TableCell
          sx={{
            ...startCol._options.cells
          }}/>
      }
      startBodyCell={
        (bodyItem, bodyDataLength) => (
          <TableCell
            rowSpan={bodyDataLength + 1}
            sx={{
              ...startCol._options.cells,
              ...startCol._options.bodyCells,
              backgroundColor: `#${112233 * bodyDataLength} !important`
            } as SxProps<Theme>}>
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
