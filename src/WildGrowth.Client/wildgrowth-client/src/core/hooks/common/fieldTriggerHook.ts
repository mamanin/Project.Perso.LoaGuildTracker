import { useEffect } from 'react';
import {
  type Control,
  type FieldValues,
  type Path,
  type PathValue,
  useWatch,
} from 'react-hook-form';

const useFieldTrigger = <TFieldValues extends FieldValues>(
  name: Path<TFieldValues>,
  control: Control<TFieldValues, void, TFieldValues>,
  action: (data: PathValue<TFieldValues, Path<TFieldValues>>) => void,
) => {
  const selectedGuild = useWatch({
    control: control,
    name: name,
  });

  useEffect(
    () => action(selectedGuild),
    [
      selectedGuild,
    ],
  );
};

export default useFieldTrigger;
