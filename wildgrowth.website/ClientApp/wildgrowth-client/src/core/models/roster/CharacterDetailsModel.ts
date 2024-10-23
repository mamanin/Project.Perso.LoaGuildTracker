
type CharacterDetailsModel = {
  id?: string;
  class: string;
  name: string;
  iLvl: string;
  image?: string;
  icon?: string;
}

export default CharacterDetailsModel;

export const initialCharacterDetailsModel :CharacterDetailsModel = {
  class: "",
  name: "",
  iLvl: "",
  image: undefined,
  icon: undefined
}