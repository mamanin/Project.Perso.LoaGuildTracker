import TableOptionModel from '../../core/models/common/TableOptionModel.ts';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Theme, Typography } from '@mui/material';
import { SxProps } from "@mui/system";
import TableContentModel from "../../core/models/common/TableContentModel.ts";
import React from "react";

type DataTableProps<T extends Record<string, any>, B> = {
  options: TableOptionModel<T>;
  content: TableContentModel<B, T>[];
  hideOverflow?: boolean;
  startHeaderCell?: React.JSX.Element;
  startBodyCell?: (item: B, bodyDataLength: number) => React.JSX.Element;
}

const DataTable = <T extends Record<string, any>, B>(props: DataTableProps<T, B>) =>
  props.content.length && (
    <TableContainer
      className="h-fit w-full"
      sx={{
        ...props.options._options.container
      }}>
      <Table stickyHeader>
        <TableHead>
          <TableRow>
            {
              props.startHeaderCell && (props.startHeaderCell)
            }
            {
              props.options._columns.map((col) => (
                !col._options.isHidden && (
                  <TableCell
                    key={`${col._key as string}-header`}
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
        {
          props.content.map((body) => (
            <TableBody key={body.key}>
              {
                props.startBodyCell && (
                  <TableRow>
                    {
                      props.startBodyCell(body.start, body.data.length)
                    }
                  </TableRow>
                )
              }
              {
                body.data.map((row) => (
                  <TableRow key={row[props.options._idRow]}>
                    {
                      props.options._columns.map((col) => (
                        !col._options.isHidden && (
                          <TableCell
                            key={`${col._key as string}-${row[props.options._idRow]}`}
                            sx={{
                              ...col._options.cells,
                              ...col._options.bodyCells
                            } as SxProps<Theme>}>
                            {
                              col._layoutBuilder({
                                  key: col._key,
                                  item: row
                                },
                                body.options
                              )
                            }
                          </TableCell>
                        )
                      ))
                    }
                  </TableRow>
                ))
              }
            </TableBody>
          ))
        }
      </Table>
    </TableContainer>
  );

export default DataTable;
