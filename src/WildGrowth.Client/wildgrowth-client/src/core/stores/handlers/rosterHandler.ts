import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import CharacterModel from "../../models/roster/CharacterModel.ts";
import { addRosterCharacter, setRosterCharacters, updateRosterCharacter } from "../features/rosterStateSlice.ts";
import { configStateSelector } from "../selectors/configStateSelector.ts";
import CharacterDisplayModel from "../../models/roster/CharacterDisplayModel.ts";

const useRosterHandler = () => {
  const { classes } = useSelector((state: RootState) => state.configState);
  const dispatch = useDispatch();

  const toCharacterDisplayModel = (character: CharacterModel): CharacterDisplayModel => ({
    ...character,
    image: configStateSelector.getClassImage({ classes: classes, classType: character.classType }),
    icon: configStateSelector.getClassIcon({ classes: classes, classType: character.classType })
  });

  const setCharacters = (characters: CharacterModel[]) => {
    dispatch(setRosterCharacters(characters.map(toCharacterDisplayModel)));
  };

  const addCharacter = (character: CharacterModel) => {
    dispatch(addRosterCharacter(toCharacterDisplayModel(character)));
  };

  const updateCharacter = (character: CharacterModel) => {
    dispatch(updateRosterCharacter(toCharacterDisplayModel(character)));
  };

  return {
    setCharacters,
    addCharacter,
    updateCharacter
  };
};

export default useRosterHandler;
