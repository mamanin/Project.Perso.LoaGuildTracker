import { Box, TextField, Typography } from '@mui/material';
import { Variant } from '@mui/material/styles/createTypography';

type EditableTypographyProps = {
  value: string;
  setValueAction: (value: string) => void;
  type?: string;
  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  isDefaultFocus?: boolean;
  variant?: Variant;
}

const EditableTypography = (props: EditableTypographyProps) => {
  return props.isEditing ? (
    <Box
      className={'mt-0.5'}
      onClick={e => e.stopPropagation()}>
      <TextField
        id={props.isDefaultFocus ? 'focus-on-update' : undefined}
        placeholder={props.placeholder ?? 'Edit...'}
        type={props.type ?? "text"}
        size="small"
        autoComplete="off"
        disabled={props.disabled}
        value={props.value}
        onChange={e => props.setValueAction(e.target.value)}
        sx={{
          maxWidth: '100%',
          minWidth: '1.875rem',
          width: `calc(1ch + ${(props.value.length > 0 ? props.value.length : props.placeholder?.length)}ch) !important`
        }}
        InputProps={{
          className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`
        }}/>
    </Box>
  ) : (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      {props.value}
    </Typography>
  );
};

export default EditableTypography;
