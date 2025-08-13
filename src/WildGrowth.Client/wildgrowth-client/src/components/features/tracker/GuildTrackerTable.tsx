import DataTable from "@/components/shared/table/DataTable.tsx";
import getGuildTrackerTableOption, { startCol } from '@/core/options/guildTrackerTableOptions.ts';
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import { trackerStateSelector } from "@/core/stores/selectors/trackerStateSelector.ts";
import { RootState } from '@/core/stores/store.ts';
import { TableCell, Theme } from "@mui/material";
import { SxProps } from "@mui/system";
import { useSelector } from 'react-redux';

const GuildTrackerTable = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector(
    (state: RootState) => configStateSelector.getTrackerRaidsColumns(state));
  const trackerData = useSelector(
    (state: RootState) => trackerStateSelector.getGuildTrackerData(state));

  return trackerData && (
    <DataTable
      options={getGuildTrackerTableOption(raidsColumns)}
      content={trackerData}
      hideOverflow={isSelecting}
      startCol={
        {
          header: (
            <TableCell
              sx={{
                ...startCol._options.cells,
                ...startCol._options.headerCells
              } as SxProps<Theme>}>
              {startCol._label}
            </TableCell>
          ),
          body: (item, height) => (
            <TableCell
              rowSpan={height + 1}
              sx={{
                ...startCol._options.cells,
                ...startCol._options.bodyCells,
                backgroundColor: `#${112233 * height} !important`
              } as SxProps<Theme>}>
              {
                startCol._layoutBuilder({
                  key: startCol._key,
                  item: item
                })
              }
            </TableCell>
          )
        }
      }/>
  );
};

export default GuildTrackerTable;
