import { MenuItem, Select, Typography } from '@mui/material';
import SelectOptionsModel from '../../core/models/common/SelectOptionsModel.ts';
import { Variant } from '@mui/material/styles/createTypography';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';
import React, { useEffect, useState } from 'react';

type SelectInputField<T> = {
  value?: T;
  options: SelectOptionsModel<T>[];
  setValueAction: (value: T) => void;
  size?: 'small' | 'medium';
  placeholder?: string;
  disabled?: boolean;
  variant?: Variant;
  additionalItems?: React.JSX.Element[];
}

const SelectInputField = <T, >(props: SelectInputField<T>) => {
  const [valueLabel, setValueLabel] = useState<string>('');

  useEffect(() => {
    setValueLabel(props.options.find(x => x.value === props.value)?.label ?? '');
  }, [props.value, props.options]);

  return (
    <Select
      displayEmpty
      size={props.size ?? 'medium'}
      disabled={props.disabled}
      value={props.value ?? '' as string}
      defaultValue=""
      onChange={e => props.setValueAction(e.target.value as T)}
      SelectDisplayProps={{
        className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`
      }}
      renderValue={() => (
        <Typography
          variant={props.variant}
          className={'ellipsis'}>
          {valueLabel == '' ? props.placeholder : valueLabel}
        </Typography>
      )}
      sx={{
        minWidth: '10rem'
      }}>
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
      {props.additionalItems?.map((item) => item)}
    </Select>
  );
};

export default SelectInputField;
