import { Box, Typography, type TypographyVariant } from '@mui/material';
import { type Control, type FieldValues, type Path, useController } from 'react-hook-form';
import FormTextField from '@/components/shared/form/FormTextField.tsx';

type EditableTypographyProps<TFieldValues extends FieldValues> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>;

  isEditing?: boolean;
  type?: 'text' | 'number';
  placeholder?: string;
  disabled?: boolean;
  hiddenError?: boolean;
  isDefaultFocus?: boolean;
  variant?: TypographyVariant;
};

const EditableTypography = <TFieldValues extends FieldValues>(
  props: EditableTypographyProps<TFieldValues>,
) => {
  const { field } = useController({ control: props.control, name: props.name });

  return props.isEditing ? (
    <Box className={'mt-0.5'}>
      <FormTextField<TFieldValues>
        control={props.control}
        disabled={props.disabled}
        hiddenError={props.hiddenError}
        isDefaultFocus={props.isDefaultFocus}
        name={props.name}
        placeholder={props.placeholder}
        size={'small'}
        style={{
          maxWidth: '100%',
          minWidth: '1.875rem',
          width: `calc(1ch + ${field.value.length > 0 ? field.value.length : props.placeholder?.length}ch) !important`,
        }}
        type={props.type}
        variant={props.variant}
      />
    </Box>
  ) : (
    <Typography className={'ellipsis'} variant={props.variant}>
      {field.value}
    </Typography>
  );
};

export default EditableTypography;
