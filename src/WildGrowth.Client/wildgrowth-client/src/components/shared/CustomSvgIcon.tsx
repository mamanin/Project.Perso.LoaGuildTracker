import { useEffect, useState } from 'react';
import { OverridableComponent } from '@mui/material/OverridableComponent';
import { createSvgIcon, SvgIconTypeMap } from '@mui/material';
import { getSvgFromUrl } from '../../core/utils/svgUtil.ts';

type CustomSvgIconProps = {
  url?: string;
  size?: "small" | "medium" | undefined;
}

const CustomSvgIcon = (props: CustomSvgIconProps) => {
  const { ClassIcon } = useCustomSvgIcon(props.url);

  return ClassIcon && (
    <ClassIcon
      fontSize={props.size || 'medium'}/>
  );
};

const useCustomSvgIcon = (url?: string) => {
  const [ClassIcon, setClassIcon] = useState<OverridableComponent<SvgIconTypeMap> & {
    muiName: string
  } | undefined>(undefined);

  useEffect(() => {
    if (!url)
      return;

    const iconName = url.match(/\/([^/]+)\.svg/)?.[1];

    if (!iconName)
      return;

    getSvgFromUrl(url)
      .then(svg =>
        setClassIcon(createSvgIcon(svg, iconName)));
  }, [url]);
  
  return {
    ClassIcon
  };
}

export default CustomSvgIcon;
