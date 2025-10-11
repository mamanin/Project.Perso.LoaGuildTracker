import { useDispatch } from 'react-redux';
import useCharacterUtils from '@/core/hooks/utils/characterUtilsHook';
import type CharacterModel from '@/core/models/roster/CharacterModel';
import {
  addCharacterToRosterState,
  setRosterState,
  updateCharacterInRosterState,
} from '@/core/stores/features/rosterStateSlice.ts';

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
    addCharacter,
    setRoster,
    updateCharacter,
  };
};

export default useRosterHandler;
