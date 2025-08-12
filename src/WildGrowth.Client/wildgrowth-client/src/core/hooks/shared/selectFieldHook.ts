import SelectOptionsModel from "@/core/models/common/SelectOptionsModel.ts";
import { useEffect, useState } from "react";

const useSelectField = <TItem, >(value: TItem | undefined, options: SelectOptionsModel<TItem>[] | undefined) => {
  const [current, setCurrent] = useState<SelectOptionsModel<TItem> | undefined>(undefined);

  useEffect(() => {
    setCurrent(options?.find(x => x.value === value));
  }, [value, options]);

  return {
    current
  };
};

export default useSelectField;
