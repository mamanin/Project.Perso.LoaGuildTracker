import { useDispatch } from "react-redux";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import { addCharacterToRosterState, setRosterState, updateCharacterInRosterState } from "../features/rosterStateSlice.ts";
import { useCallback } from "react";
import useCharacterUtils from "../../hooks/utils/characterUtilsHook.ts";

const useRosterHandler = () => {
  const dispatch = useDispatch();
  const { toCharacterDisplayModel } = useCharacterUtils();

  const setCharacters = useCallback(
    (characters: CharacterModel[]) => {
      dispatch(setRosterState(characters.map(toCharacterDisplayModel)));
    },
    [dispatch, toCharacterDisplayModel]
  );

  const addCharacter = useCallback(
    (character: CharacterModel) => {
      dispatch(addCharacterToRosterState(toCharacterDisplayModel(character)));
    },
    [dispatch, toCharacterDisplayModel]
  );

  const updateCharacter = useCallback(
    (character: CharacterModel) => {
      dispatch(updateCharacterInRosterState(toCharacterDisplayModel(character)));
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
