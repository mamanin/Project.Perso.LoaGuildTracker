import {
  InputAdornment,
  MenuItem,
  Select,
  type Theme,
  Typography,
  type TypographyVariant,
} from '@mui/material';
import type { SxProps } from '@mui/system';
import type { ReactElement } from 'react';
import { type Control, Controller, type FieldValues, type Path } from 'react-hook-form';
import type SelectOptionsModel from '@/core/models/common/SelectOptionsModel.ts';

type FormSelectFieldProps<TFieldValues extends FieldValues, TOptions> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>;
  options: SelectOptionsModel<TOptions>[];
  valueLabel: string;

  size?: 'small' | 'medium';
  placeholder?: string;
  disabled?: boolean;
  variant?: TypographyVariant;

  actions?: ReactElement;
  additionalItems?: ReactElement[];
  style?: SxProps<Theme>;
};

const FormSelectField = <TFieldValues extends FieldValues, TOptions>(
  props: FormSelectFieldProps<TFieldValues, TOptions>,
) => {
  return (
    <Controller
      control={props.control}
      name={props.name}
      render={({ field: { onChange, value }, fieldState: { error } }) => (
        <Select
          defaultValue=''
          disabled={props.disabled}
          displayEmpty
          endAdornment={
            <InputAdornment position='end' sx={{ position: 'absolute', right: '30px' }}>
              {props.actions && value && props.actions}
            </InputAdornment>
          }
          error={!!error}
          name={props.name}
          onChange={onChange}
          renderValue={() => (
            <Typography className={'ellipsis'} variant={props.variant}>
              {props.valueLabel === '' ? props.placeholder : props.valueLabel}
            </Typography>
          )}
          size={props.size ?? 'medium'}
          slotProps={{
            input: { className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}` },
          }}
          sx={{ minWidth: '10rem', ...props.style }}
          value={value}>
          <MenuItem disabled sx={{ display: 'none' }} value='' />
          {props.options.map(option => (
            <MenuItem key={option.value as string | number} value={option.value as string | number}>
              <Typography className={'ellipsis'}>{option.label}</Typography>
            </MenuItem>
          ))}
          {props.additionalItems?.map(item => item)}
        </Select>
      )}
    />
  );
};

export default FormSelectField;
