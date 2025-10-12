import { Box, Typography, type TypographyVariant } from '@mui/material';
import type { ReactElement } from 'react';
import colorConfig from '@/core/configs/colorConfig.ts';

type EntityChipProps = {
  label: string;
  toolTip?: string;
  variant?: TypographyVariant;
  prepends?: ReactElement;
  actions?: ReactElement;
};

const EntityChip = (props: EntityChipProps) => {
  return (
    <Box
      className={'default-shadow flex w-full flex-row items-center gap-3 rounded px-6 py-3'}
      sx={{ backgroundColor: colorConfig.app.backgroundColor }}>
      {props.prepends && props.prepends}

      <Box className={'flex w-full flex-col gap-1'}>
        {props.toolTip && (
          <Typography color={'red'} variant={'caption'}>
            {props.toolTip}
          </Typography>
        )}

        <Typography className={'w-full overflow-hidden text-ellipsis'} variant={props.variant}>
          {props.label}
        </Typography>
      </Box>

      {props.actions && props.actions}
    </Box>
  );
};

export default EntityChip;
