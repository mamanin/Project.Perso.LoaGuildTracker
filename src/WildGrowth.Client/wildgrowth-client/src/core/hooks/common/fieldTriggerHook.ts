import { useEffect, useEffectEvent } from 'react';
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

  const handleAction = useEffectEvent((data: PathValue<TFieldValues, Path<TFieldValues>>) =>
    action(data),
  );

  useEffect(
    () => handleAction(selectedGuild),
    [
      selectedGuild,
    ],
  );
};

export default useFieldTrigger;
