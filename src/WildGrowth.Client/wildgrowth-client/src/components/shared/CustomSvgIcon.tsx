import {useEffect, useState } from 'react';
import { SvgIcon} from '@mui/material';

type CustomSvgIconProps = {
  url?: string;
  size?: "small" | "medium";
}

const CustomSvgIcon = (props: CustomSvgIconProps) => {
  const { svgIcon } = useCustomSvgIcon(props.url);

  return svgIcon && (
    <SvgIcon
      fontSize={props.size ?? "medium"}>
      <g dangerouslySetInnerHTML={{ __html: svgIcon }} ></g>
    </SvgIcon>
  );
};

const useCustomSvgIcon = (url?: string) => {
  const [svgIcon, setSvgIcon] = useState<string | null>(null);

  useEffect(() => {
    if (!url)
      return;

    const iconName = url.match(/\/([^/]+)\.svg/)?.[1];

    if (!iconName)
      return;

    fetch(url)
      .then(response => response.text())
      .then(setSvgIcon);
  }, [url]);

  return {
    svgIcon
  };
};

export default CustomSvgIcon;
