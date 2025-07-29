import CharacterTrackerDisplayModel from "@/core/models/tracker/CharacterTrackerDisplayModel.ts";
import CharacterTrackerModel from "@/core/models/tracker/CharacterTrackerModel.ts";
import UserTrackerDisplayModel from "@/core/models/tracker/UserTrackerDisplayModel.ts";
import UserTrackerModel from "@/core/models/tracker/UserTrackerModel.ts";
import { configStateSelector } from "@/core/stores/selectors/configStateSelector.ts";
import { RootState } from "@/core/stores/store.ts";
import { useCallback } from "react";
import { useSelector } from "react-redux";

const useTrackerUtils = () => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const toCharacterTrackerDisplayModel = useCallback(
    (character: CharacterTrackerModel): CharacterTrackerDisplayModel => ({
      ...character,
      icon: configStateSelector.getClassIcon({ classes: classes, classType: character.classType })
    }),
    [classes]
  );

  const toUserTrackerDisplayModel = useCallback(
    (userTracker: UserTrackerModel): UserTrackerDisplayModel => ({
      ...userTracker,
      characters: userTracker.characters.map(toCharacterTrackerDisplayModel)
    }),
    [toCharacterTrackerDisplayModel]
  );

  return {
    toCharacterTrackerDisplayModel,
    toUserTrackerDisplayModel
  };
};

export default useTrackerUtils;
