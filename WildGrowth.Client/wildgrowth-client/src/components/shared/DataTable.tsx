import TableOptionModel from '../../core/models/common/TableOptionModel.ts';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Theme, Typography } from '@mui/material';
import { SxProps } from "@mui/system";

type DataTableProps = {
  data: any[];
  options: TableOptionModel<any>;
  hideOverflow?: boolean;
}

const DataTable = (props: DataTableProps) =>
  props.data.length && (
    <TableContainer
      className="h-fit w-full"
      sx={{
        ...props.options._options.tableContainer
      }}>
      <Table stickyHeader>
        <TableHead>
          <TableRow>
            {
              props.options._columns.map((col) => (
                !col._options.isHidden && (
                  <TableCell
                    key={`${col._key}-header`}
                    className={'bg-inherit pl-3'}
                    sx={{
                      ...col._options.cells
                    }}>
                    <Typography
                      variant="subtitle2">
                      {col._label}
                    </Typography>
                  </TableCell>
                )
              ))
            }
          </TableRow>
        </TableHead>
        <TableBody>
          {
            props.data.map((row) => (
              <TableRow key={row[props.options._idRow]}>
                {
                  props.options._columns.map((col) => (
                    !col._options.isHidden && (
                      <TableCell
                        key={`${col._key}-${row[props.options._idRow]}`}
                        sx={{
                          ...col._options.cells,
                          ...col._options.bodyCells
                        } as SxProps<Theme>}>
                        {
                          col._layoutBuilder({
                            key: col._key,
                            item: row
                          })
                        }
                      </TableCell>
                    )
                  ))
                }
              </TableRow>
            ))
          }
        </TableBody>
      </Table>
    </TableContainer>
  );

export default DataTable;
