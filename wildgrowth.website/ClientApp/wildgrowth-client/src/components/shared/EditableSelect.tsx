import { Box, Typography, Select, MenuItem, FormControl } from '@mui/material';
import * as React from 'react';
import { Variant } from '@mui/material/styles/createTypography';
import SelectOptions from '../../core/models/common/SelectOptions.ts';
import { useEffect, useState } from 'react';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';

type EditableSelectProps<T> = {
  value: T;
  options: Array<SelectOptions<T>>;
  setValueAction: (value: string) => void;
  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  variant?: Variant;
}

const EditableSelect = <T,>(props: EditableSelectProps<T>) => {
  const [valueLabel, setValueLabel] = useState<string>("");

  useEffect(() => {
    setValueLabel(props.options.find(x => x.value === props.value)?.label ?? "")
  }, [props.value, props.options]);

  return props.isEditing ? (
    <Box
      className={'mt-0.5'}
      onClick={e => e.stopPropagation()}>
      <FormControl
        size="small"
        sx={{
          maxWidth: '100%',
          minWidth: '65px',
          width: `calc(35px + 1ch + ${(valueLabel.length != '' ? valueLabel.length : props.placeholder?.length)}ch) !important`
        }}>
        <Select
          displayEmpty
          disabled={props.disabled}
          value={props.options}
          onChange={e => props.setValueAction(e.target.value as T)}
          renderValue={() => valueLabel == '' ? props.placeholder : valueLabel}
          InputProps={{
            className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`,
          }}>
          {
            props.options.map((option) => (
              <MenuItem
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
  ): (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      { valueLabel }
    </Typography>
  );
}

export default EditableSelect;