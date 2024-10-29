import { Box, FormControl, MenuItem, Select, Typography } from '@mui/material';
import * as React from 'react';
import { useEffect, useState } from 'react';
import { Variant } from '@mui/material/styles/createTypography';
import SelectOptionsModel from '../../core/models/common/SelectOptionsModel.ts';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';

type EditableSelectProps<T> = {
  value: T;
  options: SelectOptionsModel<T>[];
  setValueAction: (value: string) => void;
  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  variant?: Variant;
}

const EditableSelect = <T, >(props: EditableSelectProps<T>) => {
  const [valueLabel, setValueLabel] = useState<string>('');

  useEffect(() => {
    setValueLabel(props.options.find(x => x.value === props.value)?.label ?? '');
  }, [props.value, props.options]);

  return props.isEditing ? (
    <Box
      className={'mt-0.5'}
      onClick={e => e.stopPropagation()}>
      <FormControl
        size="small"
        sx={{
          maxWidth: '100%',
          minWidth: '3.688rem',
          width: `calc(1.813rem + 1ch + ${(valueLabel.length != '' ? valueLabel.length : props.placeholder?.length)}ch) !important`
        }}>
        <Select
          displayEmpty
          disabled={props.disabled}
          value={props.value}
          defaultValue=""
          onChange={e => props.setValueAction(e.target.value as T)}
          SelectDisplayProps={{
            className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`
          }}
          renderValue={() => (
            <Typography
              variant={props.variant}
              className={'ellipsis mt-[0.25rem]'}>
              {valueLabel == '' ? props.placeholder : valueLabel}
            </Typography>
          )}>
          <MenuItem value="" disabled/>
          {
            props.options.map((option) => (
              <MenuItem
                key={option.value as string | number}
                value={option.value as string | number}
                sx={{
                  zIndex: zIndexConfig.frontChild
                }}>
                {option.label}
              </MenuItem>
            ))
          }
        </Select>
      </FormControl>
    </Box>
  ) : (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      {valueLabel}
    </Typography>
  );
};

export default EditableSelect;