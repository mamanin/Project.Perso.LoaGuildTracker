import { floatRule, requiredRule } from "../../utils/validationUtil.ts";
import { nameof } from "ts-simple-nameof";
import CharacterModel from "./CharacterModel.ts";

type CharacterDisplayModel = CharacterModel & {
  image?: string;
  icon?: string;
}

export default CharacterDisplayModel;

export const initialCharacterDisplayModel: CharacterDisplayModel = {
  classType: '',
  name: '',
  iLvl: '',
  image: undefined,
  icon: undefined
};

const createValidatorOptions = (model: CharacterDisplayModel) => [
  {
    label: nameof<CharacterDisplayModel>(x => x.classType),
    value: model.classType,
    rules: [requiredRule]
  },
  {
    label: nameof<CharacterDisplayModel>(x => x.name),
    value: model.name,
    rules: [requiredRule]
  },
  {
    label: nameof<CharacterDisplayModel>(x => x.iLvl),
    value: model.iLvl,
    rules: [requiredRule, floatRule]
  }
];

const updateValidatorOptions = (model: CharacterDisplayModel) => [
  {
    label: nameof<CharacterDisplayModel>(x => x.iLvl),
    value: model.iLvl,
    rules: [requiredRule, floatRule]
  }
];

export {
  createValidatorOptions,
  updateValidatorOptions
};
