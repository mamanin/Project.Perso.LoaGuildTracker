import useCharacterUtils from "@/core/hooks/utils/characterUtilsHook";
import CharacterModel from "@/core/models/roster/CharacterModel";
import { addCharacterToRosterState, setRosterState, updateCharacterInRosterState } from "@/core/stores/features/rosterStateSlice.ts";
import { useCallback } from "react";
import { useDispatch } from "react-redux";

const useRosterHandler = () => {
  const dispatch = useDispatch();
  const { toCharacterDisplayModel } = useCharacterUtils();

  const setRoster = useCallback(
    (characters: CharacterModel[]) =>
      dispatch(setRosterState(characters.map(toCharacterDisplayModel))),
    [dispatch, toCharacterDisplayModel]
  );

  const addCharacter = useCallback(
    (character: CharacterModel) =>
      dispatch(addCharacterToRosterState(toCharacterDisplayModel(character))),
    [dispatch, toCharacterDisplayModel]
  );

  const updateCharacter = useCallback(
    (character: CharacterModel) =>
      dispatch(updateCharacterInRosterState(toCharacterDisplayModel(character))),
    [dispatch, toCharacterDisplayModel]
  );

  return {
    setRoster,
    addCharacter,
    updateCharacter
  };
};

export default useRosterHandler;
