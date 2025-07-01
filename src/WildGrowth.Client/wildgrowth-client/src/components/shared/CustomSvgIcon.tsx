import { useEffect, useState } from 'react';
import { OverridableComponent } from '@mui/material/OverridableComponent';
import { createSvgIcon, SvgIconTypeMap } from '@mui/material';
import { getSvgFromUrl } from '../../core/utils/svgUtil.ts';

type CustomSvgIconProps = {
  url?: string;
  size?: "small" | "medium";
}

const CustomSvgIcon = (props: CustomSvgIconProps) => {
  const { SvgIcon } = useCustomSvgIcon(props.url);

  return SvgIcon && (
    <SvgIcon
      fontSize={props.size || 'medium'}/>
  );
};

const useCustomSvgIcon = (url?: string) => {
  const [SvgIcon, setSvgIcon] = useState<OverridableComponent<SvgIconTypeMap> & {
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
        setSvgIcon(createSvgIcon(svg, iconName)));
  }, [url]);

  return {
    SvgIcon
  };
};

export default CustomSvgIcon;
