import { useSelector } from "react-redux";
import { RootState } from "../../stores/store.ts";
import { useCallback } from "react";
import CharacterTrackerModel from "../../models/tracker/CharacterTrackerModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import { configStateSelector } from "../../stores/selectors/configStateSelector.ts";
import UserTrackerModel from "../../models/tracker/UserTrackerModel.ts";
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";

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
