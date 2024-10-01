import { Box, Typography, Select, MenuItem } from '@mui/material';
import * as React from 'react';
import { Variant } from '@mui/material/styles/createTypography';
import SelectOptions from '../../core/models/common/SelectOptions.ts';
import { useEffect } from 'react';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';

type EditableSelectProps<T> = {
  value: T;
  options: Array<SelectOptions<T>>;
  setValueAction: (value: string) => void;
  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  variant?: Variant;
}

const EditableSelect = <T,>(props: EditableSelectProps<T>) => {
  const [valueLabel, setValueLabel] = React.useState("");

  useEffect(() => {
    setValueLabel(props.options.find(x => x.value === props.value)?.label ?? "")
  }, [props.value, props.options]);

  return props.isEditing ? (
    <Box
      className={'mt-0.5'}
      onClick={e => e.stopPropagation()}>
      <Select
        placeholder={props.placeholder ?? "Edit..."}
        size="small"
        disabled={props.disabled}
        value={props.options}
        onChange={e => props.setValueAction(e.target.value as T)}
        sx={{
          maxWidth: '100%',
          minWidth: '30px',
          width: `calc(25px + 1ch + ${(valueLabel != '' ? valueLabel.length : props.placeholder?.length)}ch) !important`,
        }}>
        {
          props.options.map((option) => (
            <MenuItem
              value={option.value as string | readonly string[] | number | undefined}
              sx={{
                zIndex: zIndexConfig.frontChild
              }}>
              {option.label}
            </MenuItem>
          ))
        }
      </Select>
    </Box>
  ): (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      { valueLabel }
    </Typography>
  );
}

export default EditableSelect;