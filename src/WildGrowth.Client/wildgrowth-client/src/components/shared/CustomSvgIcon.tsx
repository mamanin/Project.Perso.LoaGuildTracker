/** biome-ignore-all lint/security/noDangerouslySetInnerHtml: Could not find another way to create an icon from the retrieved svg file */
import { SvgIcon } from '@mui/material';
import { useEffect, useState } from 'react';

type CustomSvgIconProps = { url?: string; size?: 'small' | 'medium' | 'large' };

const CustomSvgIcon = (props: CustomSvgIconProps) => {
  const { svgIcon } = useCustomSvgIcon(props.url);

  return (
    svgIcon && (
      <SvgIcon fontSize={props.size ?? 'medium'}>
        <g dangerouslySetInnerHTML={{ __html: svgIcon }}></g>
      </SvgIcon>
    )
  );
};

const useCustomSvgIcon = (url?: string) => {
  const [svgIcon, setSvgIcon] = useState<string | null>(null);

  useEffect(() => {
    if (!url) return;

    fetch(url)
      .then(response => response.text())
      .then(setSvgIcon);
  }, [url]);

  return { svgIcon };
};

export default CustomSvgIcon;
