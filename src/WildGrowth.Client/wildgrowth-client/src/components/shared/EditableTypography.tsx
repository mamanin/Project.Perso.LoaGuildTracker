import { Box, Typography } from '@mui/material';
import { Variant } from '@mui/material/styles/createTypography';
import TextInputField from "./TextInputField.tsx";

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
      <TextInputField
        value={props.value}
        setValueAction={props.setValueAction}
        type={props.type}
        size={'small'}
        placeholder={props.placeholder}
        disabled={props.disabled}
        isDefaultFocus={props.isDefaultFocus}
        variant={props.variant}
        style={{
          maxWidth: '100%',
          minWidth: '1.875rem',
          width: `calc(1ch + ${(props.value.length > 0 ? props.value.length : props.placeholder?.length)}ch) !important`
        }} />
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
