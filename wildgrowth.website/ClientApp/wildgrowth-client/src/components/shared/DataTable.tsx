import TableOptionModel from '../../core/models/common/TableOptionModel.ts';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Typography } from '@mui/material';
import colorConfig from '../../core/configs/colorConfig.ts';
import AdvancementEnum from '../../core/models/tracker/AdvancementEnum.ts';

type DataTableProps = {
  data: Array<any>;
  options: TableOptionModel;
  hideOverflow?: boolean;
}

const DataTable = (props: DataTableProps) => {
  return props.data.length && (
    <TableContainer
      className='w-full h-fit'
      sx={{
        backgroundColor: colorConfig.app.hoverBackgroundColor,
      }}>
      <Table stickyHeader>
        <TableHead>
          <TableRow>
            <TableCell
              key="options-header"
              className={"sticky left-0 bg-white"}
              sx={{
                zIndex: 10000,
                width: '200px',
                minWidth: '200px',
                backgroundColor: colorConfig.app.hoverBackgroundColor
              }}>
            </TableCell>
            {
              props.options.columns.map((col) => (
                col._isDisplay && (
                  <TableCell
                    key={`${col._key}-header`}
                    sx={{
                      backgroundColor: colorConfig.app.hoverBackgroundColor
                    }}>
                    <Typography
                      variant='subtitle2'>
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
              <TableRow key={row[props.options.idRow]}>
                {
                  props.options.columns.map((col) => (
                    col._isDisplay && (
                      <TableCell key={`${col._key}-${row[props.options.idRow]}`}>
                        <Typography
                          variant="body2">
                          {
                            props.options.columns[0]._layoutBuilder({
                              advancement: AdvancementEnum.NO
                            })
                          }
                        </Typography>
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
  )
}

export default DataTable;