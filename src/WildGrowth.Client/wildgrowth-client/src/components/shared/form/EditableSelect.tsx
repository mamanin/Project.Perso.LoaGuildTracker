import { Box, Typography, type TypographyVariant } from '@mui/material';
import { type Control, type FieldValues, type Path, useController } from 'react-hook-form';
import FormSelectField from '@/components/shared/form/FormSelectField.tsx';
import useSelectField from '@/core/hooks/shared/selectFieldHook.ts';
import type SelectOptionsModel from '@/core/models/common/SelectOptionsModel.ts';

type EditableSelectProps<TFieldValues extends FieldValues, TOptions> = {
  name: Path<TFieldValues>;
  control: Control<TFieldValues, void, TFieldValues>;
  options: SelectOptionsModel<TOptions>[];

  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  variant?: TypographyVariant;
};

const EditableSelect = <TFieldValues extends FieldValues, TOptions>(
  props: EditableSelectProps<TFieldValues, TOptions>,
) => {
  const { valueLabel } = useEditableSelect<TFieldValues, TOptions>(
    props.name,
    props.control,
    props.options,
  );

  return props.isEditing ? (
    <Box
      className={'mt-0.5'}
      sx={{
        maxWidth: '100%',
        minWidth: '3.7rem',
        width: `calc(1.8rem + 1ch + ${
          valueLabel.length > 0 ? valueLabel.length : props.placeholder?.length
        }ch) !important`,
      }}>
      <FormSelectField<TFieldValues, TOptions>
        control={props.control}
        disabled={props.disabled}
        name={props.name}
        options={props.options}
        placeholder={props.placeholder}
        size='small'
        valueLabel={valueLabel}
        variant={props.variant}
      />
    </Box>
  ) : (
    <Typography className={'ellipsis'} variant={props.variant}>
      {valueLabel}
    </Typography>
  );
};

const useEditableSelect = <TFieldValues extends FieldValues, TOptions>(
  name: Path<TFieldValues>,
  control: Control<TFieldValues, void, TFieldValues>,
  options: SelectOptionsModel<TOptions>[],
) => {
  const { field } = useController({ control: control, name: name });

  const { current: currentGuild } = useSelectField<TOptions>(field.value, options);

  return { valueLabel: currentGuild?.label ?? '' };
};

export default EditableSelect;
