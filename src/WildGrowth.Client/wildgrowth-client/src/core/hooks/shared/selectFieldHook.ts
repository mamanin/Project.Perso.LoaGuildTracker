import SelectOptionsModel from "@/core/models/common/SelectOptionsModel.ts";
import { useEffect, useState } from "react";

const useSelectField = <T, >(value: T | undefined, options: SelectOptionsModel<T>[] | undefined) => {
  const [valueLabel, setValueLabel] = useState<string>('');

  useEffect(() => {
    setValueLabel(options?.find(x => x.value === value)?.label ?? '');
  }, [value, options]);

  return {
    valueLabel
  };
};

export default useSelectField;
