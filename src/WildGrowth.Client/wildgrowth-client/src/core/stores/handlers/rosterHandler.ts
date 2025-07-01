import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import { setRoster, addCharacterToRoster, updateCharacterInRoster } from "../features/rosterStateSlice.ts";
import { configStateSelector } from "../selectors/configStateSelector.ts";
import CharacterDisplayModel from "../../models/roster/CharacterDisplayModel.ts";
import { useCallback } from "react";

const useRosterHandler = () => {
  const { classes } = useSelector((state: RootState) => state.configState);
  const dispatch = useDispatch();

  const toCharacterDisplayModel = useCallback((character: CharacterModel): CharacterDisplayModel => ({
    ...character,
    image: configStateSelector.getClassImage({ classes: classes, classType: character.classType }),
    icon: configStateSelector.getClassIcon({ classes: classes, classType: character.classType })
  }), [classes]);

  const setCharacters = useCallback((characters: CharacterModel[]) => {
    dispatch(setRoster(characters.map(toCharacterDisplayModel)));
  }, [dispatch, toCharacterDisplayModel]);

  const addCharacter = useCallback((character: CharacterModel) => {
    dispatch(addCharacterToRoster(toCharacterDisplayModel(character)));
  }, [dispatch, toCharacterDisplayModel]);

  const updateCharacter = useCallback((character: CharacterModel) => {
    dispatch(updateCharacterInRoster(toCharacterDisplayModel(character)));
  }, [dispatch, toCharacterDisplayModel]);

  return {
    setCharacters,
    addCharacter,
    updateCharacter
  };
};

export default useRosterHandler;
