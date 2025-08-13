import FormSelectField from "@/components/shared/form/FormSelectField.tsx";
import useSelectField from "@/core/hooks/shared/selectFieldHook.ts";
import SelectOptionsModel from '@/core/models/common/SelectOptionsModel.ts';
import { Box, Typography, TypographyVariant } from '@mui/material';
import { Control, FieldValues, Path, useController } from "react-hook-form";

type EditableSelectProps<TFieldValues extends FieldValues, TOptions> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>;
  options: SelectOptionsModel<TOptions>[];

  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  variant?: TypographyVariant;
}

const EditableSelect = <TFieldValues extends FieldValues, TOptions, >(props: EditableSelectProps<TFieldValues, TOptions>) => {
  const { valueLabel } = useEditableSelect<TFieldValues, TOptions>(props.name, props.control, props.options);

  return props.isEditing ? (
    <Box
      className={'mt-0.5'}
      sx={{
        maxWidth: '100%',
        minWidth: '3.7rem',
        width: `calc(1.8rem + 1ch + ${
          (valueLabel.length > 0 ? valueLabel.length : props.placeholder?.length)
        }ch) !important`
      }}>
      <FormSelectField<TFieldValues, TOptions>
        name={props.name}
        control={props.control}
        options={props.options}
        valueLabel={valueLabel}
        placeholder={props.placeholder}
        size="small"
        disabled={props.disabled}
        variant={props.variant}/>
    </Box>
  ) : (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      {valueLabel}
    </Typography>
  );
};

const useEditableSelect = <TFieldValues extends FieldValues, TOptions, >(
  name: Path<TFieldValues>,
  control: Control<TFieldValues, void, TFieldValues>,
  options: SelectOptionsModel<TOptions>[]) => {
  const { field } = useController({
    name: name,
    control: control
  });

  const { current: currentGuild } = useSelectField<TOptions>(field.value, options);

  return {
    valueLabel: currentGuild?.label ?? ''
  };
};

export default EditableSelect;
