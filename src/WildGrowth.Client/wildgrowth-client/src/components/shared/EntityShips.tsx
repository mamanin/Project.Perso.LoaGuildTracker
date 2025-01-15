import React from "react";
import { Box, Typography } from "@mui/material";
import { Variant } from "@mui/material/styles/createTypography";
import colorConfig from "../../core/configs/colorConfig.ts";

type EntityShipsProps = {
  label: string;
  toolTip?: string;
  variant?: Variant | undefined;
  prepends?: React.JSX.Element | undefined;
  actions?: React.JSX.Element;
}

const EntityShips = (props:EntityShipsProps) => {
  return (
    <Box
      className={"flex flex-row gap-3 w-full default-shadow px-6 py-3 rounded items-center"}
      sx={{
        backgroundColor: colorConfig.app.backgroundColor
      }}>
      {/*// TODO: add shadows */}
      { props.prepends && props.prepends }

      <Box className={"flex flex-col gap-1 w-full"}>
        {
          props.toolTip && (
            <Typography
              variant={"caption"}
              color={"red"}>
              { props.toolTip }
            </Typography>
          )
        }

        <Typography
          variant={props.variant}
          className={'w-full overflow-hidden text-ellipsis'}>
          { props.label }
        </Typography>
      </Box>

      { props.actions && props.actions }
    </Box>
  );
};

export default EntityShips;
