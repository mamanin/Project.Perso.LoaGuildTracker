import { useSelector } from 'react-redux';
import type CharacterDisplayModel from '@/core/models/roster/CharacterDisplayModel.ts';
import type CharacterModel from '@/core/models/roster/CharacterModel.ts';
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import type { RootState } from '@/core/stores/store';

const useCharacterUtils = () => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const toCharacterDisplayModel = (character: CharacterModel): CharacterDisplayModel => ({
    ...character,
    icon: configStateSelector.getClassIcon({
      classes: classes,
      classType: character.classType,
    }),
    image: configStateSelector.getClassImage({
      classes: classes,
      classType: character.classType,
    }),
  });

  return {
    toCharacterDisplayModel,
  };
};

export default useCharacterUtils;
