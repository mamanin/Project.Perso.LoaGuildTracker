import { Theme, Typography, TypographyVariant } from '@mui/material';
import { SxProps } from '@mui/system';

type CustomLabelProps = {
  value: string;
  variant?: TypographyVariant;
  style?: SxProps<Theme>;
}

// TODO: use Typography directly in the builder
const CustomLabel = (props: CustomLabelProps) => {
  return (
    <Typography
      variant={props.variant}
      className={'overflow-hidden text-ellipsis'}
      sx={{
        ...props.style
      }}>
      {props.value}
    </Typography>
  );
};

export default CustomLabel;
