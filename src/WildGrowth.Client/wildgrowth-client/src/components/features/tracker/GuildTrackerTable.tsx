import { TableCell, type Theme } from '@mui/material';
import type { SxProps } from '@mui/system';
import { useSelector } from 'react-redux';
import DataTable from '@/components/shared/table/DataTable.tsx';
import getGuildTrackerTableOption, { startCol } from '@/core/options/guildTrackerTableOptions.ts';
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import { trackerStateSelector } from '@/core/stores/selectors/trackerStateSelector.ts';
import type { RootState } from '@/core/stores/store.ts';

const GuildTrackerTable = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const raidsColumns = useSelector((state: RootState) =>
    configStateSelector.getTrackerRaidsColumns(state),
  );
  const trackerData = useSelector((state: RootState) =>
    trackerStateSelector.getGuildTrackerData(state),
  );

  return (
    trackerData && (
      <DataTable
        content={trackerData}
        hideOverflow={isSelecting}
        options={getGuildTrackerTableOption(raidsColumns)}
        startCol={{
          // BEGIN-NOSCAN
          body: (item, height) => (
            <TableCell
              rowSpan={height + 1}
              sx={
                {
                  ...startCol._options.cells,
                  ...startCol._options.bodyCells,
                  backgroundColor: `#${112233 * height} !important`,
                } as SxProps<Theme>
              }>
              {startCol._layoutBuilder({ item: item, key: startCol._key })}
            </TableCell>
          ),
          // END-NOSCAN
          header: (
            <TableCell
              sx={
                { ...startCol._options.cells, ...startCol._options.headerCells } as SxProps<Theme>
              }>
              {startCol._label}
            </TableCell>
          ),
        }}
      />
    )
  );
};

export default GuildTrackerTable;
