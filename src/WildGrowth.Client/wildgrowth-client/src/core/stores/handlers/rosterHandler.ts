import useCharacterUtils from "@/core/hooks/utils/characterUtilsHook";
import CharacterModel from "@/core/models/roster/CharacterModel";
import { addCharacterToRosterState, setRosterState, updateCharacterInRosterState } from "@/core/stores/features/rosterStateSlice.ts";
import { useDispatch } from "react-redux";

const useRosterHandler = () => {
  const dispatch = useDispatch();
  const { toCharacterDisplayModel } = useCharacterUtils();

  const setRoster = (characters: CharacterModel[]) =>
    dispatch(setRosterState(characters.map(toCharacterDisplayModel)));

  const addCharacter = (character: CharacterModel) =>
    dispatch(addCharacterToRosterState(toCharacterDisplayModel(character)));

  const updateCharacter = (character: CharacterModel) =>
    dispatch(updateCharacterInRosterState(toCharacterDisplayModel(character)));

  return {
    setRoster,
    addCharacter,
    updateCharacter
  };
};

export default useRosterHandler;
