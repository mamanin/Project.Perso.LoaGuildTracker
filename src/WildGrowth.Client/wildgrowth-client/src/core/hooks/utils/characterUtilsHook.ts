import CharacterDisplayModel from "@/core/models/roster/CharacterDisplayModel.ts";
import CharacterModel from "@/core/models/roster/CharacterModel.ts";
import { configStateSelector } from "@/core/stores/selectors/configStateSelector.ts";
import { RootState } from "@/core/stores/store";
import { useCallback } from "react";
import { useSelector } from "react-redux";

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
