import { Box, FormControl, MenuItem, Select, Typography } from '@mui/material';
import * as React from 'react';
import { useEffect, useState } from 'react';
import { Variant } from '@mui/material/styles/createTypography';
import SelectOptionsModel from '../../core/models/common/SelectOptionsModel.ts';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';
import SelectInputField from './SelectInputField.tsx';

type EditableSelectProps<T> = {
  value: T;
  options: SelectOptionsModel<T>[];
  setValueAction: (value: T) => void;
  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  variant?: Variant;
}

const EditableSelect = <T, >(props: EditableSelectProps<T>) => {
  const [valueLabel, setValueLabel] = useState<string>('');

  useEffect(() => {
    setValueLabel(props.options.find(x => x.value === props.value)?.label ?? '');
  }, [props.value, props.options]);

  return props.isEditing ? (
    <Box
      className={'mt-0.5'}
      onClick={e => e.stopPropagation()}>
      <FormControl
        sx={{
          maxWidth: '100%',
          minWidth: '3.7rem',
          width: `calc(1.8rem + 1ch + ${(valueLabel.length != '' ? valueLabel.length : props.placeholder?.length)}ch) !important`
        }}>
        <SelectInputField<T>
          value={props.value}
          options={props.options}
          setValueAction={props.setValueAction}
          size="small"
          placeholder={props.placeholder}
          disabled={props.disabled}
          variant={props.variant} />
      </FormControl>
    </Box>
  ) : (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      {valueLabel}
    </Typography>
  );
};

export default EditableSelect;