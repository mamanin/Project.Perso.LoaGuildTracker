import { Typography } from '@mui/material';
import { Variant } from '@mui/material/styles/createTypography';

type CustomLabelProps = {
  value: string;
  color?: string;
  variant?: Variant | undefined;
  fontWeight?: string;
  fontSize?: string;
}

const CustomLabel = (props: CustomLabelProps) => {
  return (
    <Typography
      variant={props.variant}
      fontSize={props.fontSize}
      fontWeight={props.fontWeight}
      className={'overflow-hidden text-ellipsis'}>
      {props.value}
    </Typography>
  );
};

export default CustomLabel;