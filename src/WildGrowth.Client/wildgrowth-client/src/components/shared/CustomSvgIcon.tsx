import { useEffect, useState } from 'react';
import { OverridableComponent } from '@mui/material/OverridableComponent';
import { createSvgIcon, SvgIconTypeMap } from '@mui/material';
import { getSvgFromUrl } from '../../core/utils/svgUtil.ts';

type CustomSvgIconProps = {
  url?: string;
  size?: "small" | "medium" | undefined;
}

const CustomSvgIcon = (props: CustomSvgIconProps) => {
  const [ClassIcon, setClassIcon] = useState<OverridableComponent<SvgIconTypeMap> & {
    muiName: string
  } | undefined>(undefined);

  useEffect(() => {
    if (!props.url)
      return;

    const iconName = props.url.match(/\/([^/]+)\.svg/)?.[1];

    if (!iconName)
      return;

    getSvgFromUrl(props.url)
      .then(svg =>
        setClassIcon(createSvgIcon(svg, iconName)));
  }, [props.url]);

  return ClassIcon && (
    <ClassIcon
      fontSize={props.size || 'medium'}/>
  );
};

export default CustomSvgIcon;
