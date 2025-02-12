import { useId, useLayoutEffect, useState } from "react";

const useRenderCardList = (minWidth: number) => {
  const [itemsPerRow, setItemsPerRow] = useState<number>(0);
  const id = useId();
  const containerId = id + '-container';

  useLayoutEffect(() => {
    renderItemsPerRow();
    window.addEventListener('resize', renderItemsPerRow);

    return () => window.removeEventListener('resize', renderItemsPerRow);
  }, []);

  const renderItemsPerRow = () => {
    const containerWidth = document.getElementById(containerId)?.clientWidth ?? 0;
    setItemsPerRow(Math.floor(containerWidth / (minWidth)));
  };

  return {
    itemsPerRow,
    containerId
  }
}

export default useRenderCardList;
