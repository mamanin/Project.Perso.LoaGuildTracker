import CharacterDisplayModel from "../../../models/roster/CharacterDisplayModel.ts";
import { useCallback, useState } from "react";
import { nameof } from "ts-simple-nameof";
import { configStateSelector } from "../../../stores/selectors/configStateSelector.ts";
import { useSelector } from "react-redux";
import { RootState } from "../../../stores/store.ts";
import CharacterFormModel, { initialCharacterFormModel } from "../../../models/roster/CharacterFormModel.ts";

const useCharacterFormModel = (initialState: CharacterDisplayModel | undefined) => {
  const [character, setCharacter] = useState<CharacterFormModel>(initialState ?? initialCharacterFormModel);
  const { classes } = useSelector((state: RootState) => state.configState);

  const handleStateChange = (name: string, value: string) =>
    setCharacter((prevState) => ({
      ...prevState,
      [name]: value,
      ...(name == nameof<CharacterDisplayModel>(x => x.classType)
        && {
          image: configStateSelector.getClassImage({ classes: classes, classType: value }),
          icon: configStateSelector.getClassIcon({ classes: classes, classType: value })
        })
    }));

  const resetState = useCallback(
    () => setCharacter(initialState ?? initialCharacterFormModel),
    [initialState]
  );

  return {
    characterState: character,
    handleChange: handleStateChange,
    reset: resetState
  };
};

export default useCharacterFormModel;
