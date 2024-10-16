
type CharacterDetailsModel = {
  id?: string;
  class: string;
  name: string;
  ilvl: string;
  image?: string;
  icon?: string;
}

export default CharacterDetailsModel;

export const initialCharacterDetailsModel :CharacterDetailsModel = {
  class: "",
  name: "",
  ilvl: "",
  image: undefined,
  icon: undefined
}