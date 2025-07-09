import { useCallback } from "react";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import CharacterDisplayModel from "../../models/roster/CharacterDisplayModel.ts";
import { configStateSelector } from "../../stores/selectors/configStateSelector.ts";
import { useSelector } from "react-redux";
import { RootState } from "../../stores/store.ts";

const useCharacterUtils = () => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const toCharacterDisplayModel = useCallback(
    (character: CharacterModel): CharacterDisplayModel => ({
      ...character,
      image: configStateSelector.getClassImage({ classes: classes, classType: character.classType }),
      icon: configStateSelector.getClassIcon({ classes: classes, classType: character.classType })
    }),
    [classes]
  );

  return {
    toCharacterDisplayModel
  };
};

export default useCharacterUtils;
