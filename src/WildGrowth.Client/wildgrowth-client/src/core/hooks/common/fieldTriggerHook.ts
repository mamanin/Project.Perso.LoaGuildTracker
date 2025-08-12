import { useEffect } from "react";
import { Control, FieldValues, Path, PathValue, useWatch } from "react-hook-form";

const useFieldTrigger = <TFieldValues extends FieldValues, >(
  name: Path<TFieldValues>,
  control: Control<TFieldValues, void, TFieldValues>,
  action: (data: PathValue<TFieldValues, Path<TFieldValues>>) => void
) => {
  const selectedGuild = useWatch({
    name: name,
    control: control
  });

  useEffect(
    () => action(selectedGuild),
    [selectedGuild]
  );
};

export default useFieldTrigger;
