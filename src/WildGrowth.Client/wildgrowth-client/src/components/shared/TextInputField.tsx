import { TextField, Theme, TypographyVariant } from '@mui/material';
import { SxProps } from "@mui/system";

type TextInputFieldProps = {
  value: string;
  setValueAction: (value: string) => void;
  size?: 'small' | 'medium';
  type?: string;
  placeholder?: string;
  disabled?: boolean;
  isDefaultFocus?: boolean;
  variant?: TypographyVariant;
  style?: SxProps<Theme>;
  fullwidth?: boolean;
}

const TextInputField = (props: TextInputFieldProps) => {
  return (
    <TextField
      id={props.isDefaultFocus ? 'focus-on-update' : undefined}
      placeholder={props.placeholder ?? 'Edit...'}
      type={props.type ?? "text"}
      size={props.size ?? 'medium'}
      autoComplete="off"
      disabled={props.disabled}
      value={props.value}
      onChange={e => props.setValueAction(e.target.value)}
      sx={props.style}
      slotProps={{
          input: {
            className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`
          }
      }}
      fullWidth={props.fullwidth}/>
  );
};

export default TextInputField;
