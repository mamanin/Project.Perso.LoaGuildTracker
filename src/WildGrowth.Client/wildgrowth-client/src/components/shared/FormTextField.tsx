import { TextField, Theme, TypographyVariant } from '@mui/material';
import { SxProps } from "@mui/system";
import { Control, Controller, FieldValues, Path } from "react-hook-form";

type FormTextFieldProps<TFieldValues extends FieldValues> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>

  isDefaultFocus?: boolean;
  placeholder?: string;
  size?: 'small' | 'medium';
  type?: 'text' | 'number';
  disabled?: boolean;
  hiddenError?: boolean;
  fullwidth?: boolean;
  style?: SxProps<Theme>;
  variant?: TypographyVariant;
}

const FormTextField = <TFieldValues extends FieldValues, >(props: FormTextFieldProps<TFieldValues>) => {
  return (
    <Controller
      name={props.name}
      control={props.control}
      render={
        ({
           field: { onChange, value },
           fieldState: { error }
         }) => (
            <TextField
              id={props.isDefaultFocus ? 'focus-on-update' : undefined}
              placeholder={props.placeholder ?? 'Edit...'}
              size={props.size ?? 'medium'}
              type={props.type ?? 'text'}
              disabled={props.disabled}
              autoComplete="off"
              value={value}
              onChange={onChange}
              fullWidth={props.fullwidth}
              error={!!error}
              helperText={!props.hiddenError && error ? error.message : null}
              sx={props.style}
              slotProps={{
                input: {
                  className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`
                }
              }}/>
        )}
    />
  );
};

export default FormTextField;
