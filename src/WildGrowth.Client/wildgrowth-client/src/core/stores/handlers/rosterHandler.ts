import { useDispatch } from "react-redux";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import { addCharacterToRoster, setRoster, updateCharacterInRoster } from "../features/rosterStateSlice.ts";
import { useCallback } from "react";
import useCharacterUtils from "../../hooks/utils/characterUtilsHook.ts";

const useRosterHandler = () => {
  const dispatch = useDispatch();
  const { toCharacterDisplayModel } = useCharacterUtils();

  const setCharacters = useCallback(
    (characters: CharacterModel[]) => {
      dispatch(setRoster(characters.map(toCharacterDisplayModel)));
    },
    [dispatch, toCharacterDisplayModel]
  );

  const addCharacter = useCallback(
    (character: CharacterModel) => {
      dispatch(addCharacterToRoster(toCharacterDisplayModel(character)));
    },
    [dispatch, toCharacterDisplayModel]
  );

  const updateCharacter = useCallback(
    (character: CharacterModel) => {
      dispatch(updateCharacterInRoster(toCharacterDisplayModel(character)));
    },
    [dispatch, toCharacterDisplayModel]
  );

  return {
    setCharacters,
    addCharacter,
    updateCharacter
  };
};

export default useRosterHandler;
