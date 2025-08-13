import FormTextField from "@/components/shared/form/FormTextField.tsx";
import { Box, Typography, TypographyVariant } from '@mui/material';
import { Control, FieldValues, Path, useController } from "react-hook-form";

type EditableTypographyProps<TFieldValues extends FieldValues> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>

  isEditing?: boolean;
  type?: 'text' | 'number';
  placeholder?: string;
  disabled?: boolean;
  hiddenError?: boolean;
  isDefaultFocus?: boolean;
  variant?: TypographyVariant;
}

const EditableTypography = <TFieldValues extends FieldValues, >(props: EditableTypographyProps<TFieldValues>) => {
  const { field } = useController({
    name: props.name,
    control: props.control
  });

  return props.isEditing ? (
    <Box
      className={'mt-0.5'}>
      <FormTextField<TFieldValues>
        name={props.name}
        control={props.control}
        isDefaultFocus={props.isDefaultFocus}
        placeholder={props.placeholder}
        size={'small'}
        type={props.type}
        disabled={props.disabled}
        hiddenError={props.hiddenError}
        variant={props.variant}
        style={{
          maxWidth: '100%',
          minWidth: '1.875rem',
          width: `calc(1ch + ${(field.value.length > 0 ? field.value.length : props.placeholder?.length)}ch) !important`
        }}/>
    </Box>
  ) : (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      {field.value}
    </Typography>
  );
};

export default EditableTypography;
