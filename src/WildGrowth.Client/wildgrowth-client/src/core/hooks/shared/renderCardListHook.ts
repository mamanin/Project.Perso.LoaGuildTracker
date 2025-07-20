import { useCallback, useId, useLayoutEffect, useState } from "react";

const useRenderCardList = (minWidth: number) => {
  const [itemsPerRow, setItemsPerRow] = useState<number>(0);
  const containerId = useId() + '-container';

  const renderItemsPerRow = useCallback(
    () => {
      const containerWidth = document.getElementById(containerId)?.clientWidth ?? 0;
      setItemsPerRow(Math.floor(containerWidth / (minWidth)));
    },
    [containerId, minWidth]
  );

  useLayoutEffect(() => {
    renderItemsPerRow();
    window.addEventListener('resize', renderItemsPerRow);

    return () => window.removeEventListener('resize', renderItemsPerRow);
  }, [renderItemsPerRow]);

  return {
    containerId,
    itemsPerRow
  };
};

export default useRenderCardList;
