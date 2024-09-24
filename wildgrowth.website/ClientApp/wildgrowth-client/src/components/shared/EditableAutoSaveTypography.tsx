import { ChangeEvent, ReactNode, useState } from 'react';
import { Box, TextField } from '@mui/material';
import * as React from 'react';

type EditableTypographyProps = {
  value: string;
  setValueAction: (value: string) => void;
  isEditing?: boolean;
  placeholder?: string;
  disabled?: boolean;
  containerClasses?: string;
  children: ReactNode;
}

const EditableAutoSaveTypography = (props: EditableTypographyProps) => {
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
    <Box
      className={props.containerClasses}
      onClick={e => e.stopPropagation()}>
      <TextField
        placeholder={props.placeholder ?? "Edit..."}
        size="small"
        fullWidth
        disabled={props.disabled}
        value={editValue}
        onChange={handleChange}
        onKeyUp={setTypeTimeout}
        onKeyDown={clearTypeTimeout}
      />
    </Box>
  ): (
    <>
      { props.children }
    </>
  );
}

export default EditableAutoSaveTypography;