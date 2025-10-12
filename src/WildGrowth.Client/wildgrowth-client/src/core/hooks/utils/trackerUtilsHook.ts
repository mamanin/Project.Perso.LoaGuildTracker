import { useSelector } from 'react-redux';
import type CharacterTrackerDisplayModel from '@/core/models/tracker/CharacterTrackerDisplayModel.ts';
import type CharacterTrackerModel from '@/core/models/tracker/CharacterTrackerModel.ts';
import type UserTrackerDisplayModel from '@/core/models/tracker/UserTrackerDisplayModel.ts';
import type UserTrackerModel from '@/core/models/tracker/UserTrackerModel.ts';
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import type { RootState } from '@/core/stores/store.ts';

const useTrackerUtils = () => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const toCharacterTrackerDisplayModel = (
    character: CharacterTrackerModel,
  ): CharacterTrackerDisplayModel => ({
    ...character,
    icon: configStateSelector.getClassIcon({
      classes: classes,
      classType: character.classType,
    }),
  });

  const toUserTrackerDisplayModel = (userTracker: UserTrackerModel): UserTrackerDisplayModel => ({
    ...userTracker,
    characters: userTracker.characters.map(toCharacterTrackerDisplayModel),
  });

  return {
    toCharacterTrackerDisplayModel,
    toUserTrackerDisplayModel,
  };
};

export default useTrackerUtils;
