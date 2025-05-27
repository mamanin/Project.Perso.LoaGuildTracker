import React, { CSSProperties, useEffect, useState } from "react";

const useCenteredPosition = (
  isDisplayed: boolean,
  htmlItemRef: React.RefObject<HTMLDivElement | null>
) => {
  const [centerPoint, setCenterPoint] = useState<CSSProperties | undefined>(undefined);

  useEffect(() => {
    if (!htmlItemRef.current)
      return;

    const rect = htmlItemRef.current.getBoundingClientRect();

    setCenterPoint({
      top: `${rect.top + rect.height / 2}px`,
      left: `${rect.left + rect.width / 2}px`
    });

    return () => setCenterPoint(undefined);
  }, [isDisplayed, htmlItemRef]);

  return {
    centerPoint
  };
};

export default useCenteredPosition;
