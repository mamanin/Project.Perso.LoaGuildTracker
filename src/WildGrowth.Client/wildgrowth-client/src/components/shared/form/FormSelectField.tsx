import SelectOptionsModel from '@/core/models/common/SelectOptionsModel.ts';
import { InputAdornment, MenuItem, Select, Theme, Typography, TypographyVariant } from '@mui/material';
import { SxProps } from "@mui/system";
import { ReactElement } from 'react';
import { Control, Controller, FieldValues, Path } from "react-hook-form";

type FormSelectFieldProps<TFieldValues extends FieldValues, TOptions> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>
  options: SelectOptionsModel<TOptions>[];
  valueLabel: string;

  size?: 'small' | 'medium';
  placeholder?: string;
  disabled?: boolean;
  variant?: TypographyVariant;

  actions?: ReactElement;
  additionalItems?: ReactElement[];
  style?: SxProps<Theme>;
}

const FormSelectField = <TFieldValues extends FieldValues, TOptions, >(props: FormSelectFieldProps<TFieldValues, TOptions>) => {
  return (
    <Controller
      name={props.name}
      control={props.control}
      render={
        ({
           field: { onChange, value },
           fieldState: { error }
         }) => (
          <Select
            name={props.name}
            displayEmpty
            size={props.size ?? 'medium'}
            disabled={props.disabled}
            value={value}
            defaultValue=""
            onChange={onChange}
            error={!!error}
            slotProps={{
              input: {
                className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`
              }
            }}
            renderValue={() => (
              <Typography
                variant={props.variant}
                className={'ellipsis'}>
                {props.valueLabel === '' ? props.placeholder : props.valueLabel}
              </Typography>
            )}
            endAdornment={
              <InputAdornment
                position="end"
                sx={{
                  position: 'absolute',
                  right: "30px"
                }}>
                {props.actions && value && props.actions}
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
        )}
    />
  );
};

export default FormSelectField;
