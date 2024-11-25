import { Theme, Typography } from '@mui/material';
import { Variant } from '@mui/material/styles/createTypography';
import { SxProps } from '@mui/system';

type CustomLabelProps = {
  value: string;
  variant?: Variant | undefined;
  style?: SxProps<Theme>;
}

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