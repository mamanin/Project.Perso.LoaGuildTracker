import { ChangeEvent, ReactNode, useState } from 'react';
import { Box, TextField, Typography } from '@mui/material';
import * as React from 'react';
import { Variant } from '@mui/material/styles/createTypography';

type EditableTypographyProps = {
  value: string;
  setValueAction: (value: string) => void;
  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  variant?: Variant;
}

const EditableTypography = (props: EditableTypographyProps) => {
  const [editValue, setEditValue] = useState<string>(props.value ?? "");
  let typeTimeout: ReturnType<typeof setTimeout> | undefined;

  const handleChange = (event: ChangeEvent<HTMLTextAreaElement|HTMLInputElement>) => {
    setEditValue(event.target.value);
  };

  const setTypeTimeout = () => {
    clearTypeTimeout();

    typeTimeout = setTimeout(() => {
      props.setValueAction(editValue);
    }, 500);
  };

  const clearTypeTimeout = () => {
    clearTimeout(typeTimeout);
  };

  return props.isEditing ? (
    <Box onClick={e => e.stopPropagation()}>
      <TextField
        placeholder={props.placeholder ?? "Edit..."}
        size="small"
        disabled={props.disabled}
        value={editValue}
        onChange={handleChange}
        onKeyUp={setTypeTimeout}
        onKeyDown={clearTypeTimeout}
        sx={{
          maxWidth: '100%',
          minWidth: '30px',
          width: `calc(1ch + ${(editValue.length != '' ? editValue.length : props.placeholder?.length)}ch) !important`,
        }}
        InputProps={{
          className: `${props.variant ? `MuiInputBase-input-${props.variant}` : ''}`,
        }}
      />
    </Box>
  ): (
    <Typography
      variant={props.variant}
      className={'ellipsis'}>
      { props.value }
    </Typography>
  );
}

export default EditableTypography;