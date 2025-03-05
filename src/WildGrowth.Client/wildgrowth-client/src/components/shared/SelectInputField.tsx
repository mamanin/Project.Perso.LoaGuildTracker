import { MenuItem, Select, Theme, Typography } from '@mui/material';
import SelectOptionsModel from '../../core/models/common/SelectOptionsModel.ts';
import { Variant } from '@mui/material/styles/createTypography';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';
import React from 'react';
import { SxProps } from "@mui/system";
import useSelectField from "../../core/hooks/shared/selectFieldHook.ts";

type SelectInputField<T> = {
  value?: T;
  options: SelectOptionsModel<T>[];
  setValueAction: (value: T) => void;
  size?: 'small' | 'medium';
  placeholder?: string;
  disabled?: boolean;
  variant?: Variant;
  actions?: React.JSX.Element;
  additionalItems?: React.JSX.Element[];
  style?: SxProps<Theme>;
}

const SelectInputField = <T, >(props: SelectInputField<T>) => {
  const { valueLabel } = useSelectField<T>(props.value, props.options);

  return props.options.length > 0 && (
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
        minWidth: '10rem',
        ...props.style
      }}>
      <MenuItem value="" disabled sx={{display: 'none'}}/>
      {
        props.options.map((option) => (
          <MenuItem
            key={option.value as string | number}
            value={option.value as string | number}
            className="flex justify-between w-full"
            sx={{
              zIndex: zIndexConfig.frontChild
            }}>
            <Typography
              className={'ellipsis'}>
              {option.label}
            </Typography>

            {props.actions && props.value === option.value && props.actions}
          </MenuItem>
        ))
      }
      {props.additionalItems?.map((item) => item)}
    </Select>
  );
};

export default SelectInputField;
