import { useEffect, useState } from 'react';
import { OverridableComponent } from '@mui/material/OverridableComponent';
import { createSvgIcon, SvgIconTypeMap } from '@mui/material';
import { svgUtil } from '../../core/utils/svgUtil.ts';

type CustomSvgIconProps = {
  url: string;
  color?: string;
}

const CustomSvgIcon = (props: CustomSvgIconProps) => {
  const [ClassIcon, setClassIcon] = useState<OverridableComponent<SvgIconTypeMap> & {
    muiName: string
  } | undefined>(undefined);

  useEffect(() => {
    svgUtil.getSvgFromUrl(props.url)
      .then(svg => setClassIcon(createSvgIcon(svg, 'ClassSvg')));
  }, [props]);

  return ClassIcon ? (
    <ClassIcon
      fontSize="small"
      color={props.color}/>
  ) : (
    <></>
  );
};

export default CustomSvgIcon;