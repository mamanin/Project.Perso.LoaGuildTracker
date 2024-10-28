import TableOptionModel from '../../core/models/common/TableOptionModel.ts';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Typography } from '@mui/material';
import colorConfig from '../../core/configs/colorConfig.ts';
import AdvancementEnum from '../../core/models/tracker/AdvancementEnum.ts';

type DataTableProps = {
  data: any[];
  options: TableOptionModel<any>;
  hideOverflow?: boolean;
}

const DataTable = (props: DataTableProps) => {

  console.log(props.data);

  return props.data.length && (
    <TableContainer
      className="w-full h-fit"
      sx={{
        backgroundColor: colorConfig.app.hoverBackgroundColor
      }}>
      <Table stickyHeader>
        <TableHead>
          <TableRow>
            {
              props.options.columns.map((col) => (
                col._isDisplay && (
                  <TableCell
                    key={`${col._key}-header`}
                    sx={{
                      backgroundColor: colorConfig.app.hoverBackgroundColor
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
              <TableRow key={row[props.options.idRow]}>
                {
                  props.options.columns.map((col) => (
                    col._isDisplay && (
                      <TableCell key={`${col._key}-${row[props.options.idRow]}`}>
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
};

export default DataTable;