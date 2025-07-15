import { InputAdornment, MenuItem, Select, Theme, Typography, TypographyVariant } from '@mui/material';
import SelectOptionsModel from '../../core/models/common/SelectOptionsModel.ts';
import { ReactElement } from 'react';
import { SxProps } from "@mui/system";
import useSelectField from "../../core/hooks/shared/selectFieldHook.ts";

type SelectInputFieldProps<T> = {
  value?: T;
  options: SelectOptionsModel<T>[];
  setValueAction: (value: T) => void;
  size?: 'small' | 'medium';
  placeholder?: string;
  disabled?: boolean;
  variant?: TypographyVariant;
  actions?: ReactElement;
  additionalItems?: ReactElement[];
  style?: SxProps<Theme>;
}

const SelectInputField = <T, >(props: SelectInputFieldProps<T>) => {
  const { valueLabel } = useSelectField<T>(props.value, props.options);

  return (
    <Select
      displayEmpty
      size={props.size ?? 'medium'}
      disabled={props.disabled}
      value={props.value ?? '' as string}
      defaultValue=""
      onChange={e => props.setValueAction(e.target.value as T)}
      slotProps={{
        input: {
          className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`
        }
      }}
      renderValue={() => (
        <Typography
          variant={props.variant}
          className={'ellipsis'}>
          {valueLabel == '' ? props.placeholder : valueLabel}
        </Typography>
      )}
      endAdornment={
        <InputAdornment
          position="end"
          sx={{
            position: 'absolute',
            right: "30px"
          }}>
          {
            props.actions && props.value
              ? props.actions
              : undefined
          }
        </InputAdornment>
      }
      sx={{
        minWidth: '10rem',
        ...props.style
      }}>
      <MenuItem value="" disabled sx={{ display: 'none' }}/>
      {
        props.options.map((option) => (
          <MenuItem
            key={option.value as string | number}
            value={option.value as string | number}>
            <Typography
              className={'ellipsis'}>
              {option.label}
            </Typography>
          </MenuItem>
        ))
      }
      {
        props.additionalItems?.map(
          (item) => item
        )
      }
    </Select>
  );
};

export default SelectInputField;
