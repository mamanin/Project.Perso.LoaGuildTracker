import { TextField, type Theme, type TypographyVariant } from '@mui/material';
import type { SxProps } from '@mui/system';
import { type Control, Controller, type FieldValues, type Path } from 'react-hook-form';

type FormTextFieldProps<TFieldValues extends FieldValues> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>;

  isDefaultFocus?: boolean;
  placeholder?: string;
  size?: 'small' | 'medium';
  type?: 'text' | 'number';
  disabled?: boolean;
  hiddenError?: boolean;
  fullwidth?: boolean;
  style?: SxProps<Theme>;
  variant?: TypographyVariant;
};

const FormTextField = <TFieldValues extends FieldValues>(
  props: FormTextFieldProps<TFieldValues>,
) => {
  return (
    <Controller
      control={props.control}
      name={props.name}
      render={({ field: { onChange, value }, fieldState: { error } }) => (
        <TextField
          autoComplete='off'
          disabled={props.disabled}
          error={!!error}
          fullWidth={props.fullwidth}
          helperText={!props.hiddenError && error ? error.message : null}
          id={props.isDefaultFocus ? 'focus-on-update' : undefined}
          name={props.name}
          onChange={onChange}
          placeholder={props.placeholder ?? 'Edit...'}
          size={props.size ?? 'medium'}
          slotProps={{
            input: { className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}` },
          }}
          sx={props.style}
          type={props.type ?? 'text'}
          value={value}
        />
      )}
    />
  );
};

export default FormTextField;
