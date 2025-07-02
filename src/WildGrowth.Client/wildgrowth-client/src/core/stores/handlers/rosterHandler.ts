import { useDispatch } from "react-redux";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import { setRoster, addCharacterToRoster, updateCharacterInRoster, setTracker } from "../features/rosterStateSlice.ts";
import { useCallback } from "react";
import useCharacterUtils from "../../hooks/utils/characterUtilsHook.ts";
import UserTrackerModel from "../../models/tracker/UserTrackerModel.ts";
import useTrackerUtils from "../../hooks/utils/trackerUtilsHook.ts";

const useRosterHandler = () => {
  const dispatch = useDispatch();
  const { toCharacterDisplayModel } = useCharacterUtils();
  const { toUserTrackerDisplayModel } = useTrackerUtils();

  const setCharacters = useCallback((characters: CharacterModel[]) => {
    dispatch(setRoster(characters.map(toCharacterDisplayModel)));
  }, [dispatch, toCharacterDisplayModel]);

  const addCharacter = useCallback((character: CharacterModel) => {
    dispatch(addCharacterToRoster(toCharacterDisplayModel(character)));
  }, [dispatch, toCharacterDisplayModel]);

  const updateCharacter = useCallback((character: CharacterModel) => {
    dispatch(updateCharacterInRoster(toCharacterDisplayModel(character)));
  }, [dispatch, toCharacterDisplayModel]);

  const setRosterTracker = useCallback((tracker: UserTrackerModel) => {
    dispatch(setTracker(toUserTrackerDisplayModel(tracker)));
  }, [dispatch, toUserTrackerDisplayModel]);

  return {
    setCharacters,
    addCharacter,
    updateCharacter,
    setRosterTracker
  };
};

export default useRosterHandler;
