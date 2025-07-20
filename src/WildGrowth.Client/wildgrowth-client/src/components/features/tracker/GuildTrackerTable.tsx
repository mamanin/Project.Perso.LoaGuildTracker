import DataTable from '../../shared/DataTable.tsx';
import getGuildTrackerTableOption, { startCol } from '../../../core/options/guildTrackerTableOptions.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../../core/stores/store.ts';
import { configStateSelector } from '../../../core/stores/selectors/configStateSelector.ts';
import { trackerStateSelector } from "../../../core/stores/selectors/trackerStateSelector.ts";
import { TableCell, Theme } from "@mui/material";
import { SxProps } from "@mui/system";

const GuildTrackerTable = () => {
  const { isSelecting, raidsColumns, trackerData } = useGuildTrackerTable();

  return trackerData && (
    <DataTable
      options={getGuildTrackerTableOption(raidsColumns)}
      content={trackerData}
      hideOverflow={isSelecting}
      startHeaderCell={
        <TableCell
          sx={{
            ...startCol._options.cells
          }}/>
      }
      startBodyCell={
        (item, bodyDataLength) => (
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
                item: item
              })
            }
          </TableCell>
        )
      }/>
  );
};

const useGuildTrackerTable = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector(
    (state: RootState) => configStateSelector.getTrackerRaidsColumns(state));
  const trackerData = useSelector(
    (state: RootState) => trackerStateSelector.getGuildTrackerData(state));

  return {
    isSelecting,
    raidsColumns,
    trackerData
  };
};

export default GuildTrackerTable;
