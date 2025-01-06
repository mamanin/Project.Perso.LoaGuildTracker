import { floatRule, requiredRule } from "../../utils/validationUtil.ts";
import { nameof } from "ts-simple-nameof";

type CharacterDetailsModel = {
  id?: string;
  classType: string;
  name: string;
  iLvl: string;
  image?: string;
  icon?: string;
}

export default CharacterDetailsModel;

export const initialCharacterDetailsModel: CharacterDetailsModel = {
  classType: '',
  name: '',
  iLvl: '',
  image: undefined,
  icon: undefined
};

const createValidatorOptions = (model: CharacterDetailsModel) => [
  {
    label: nameof<CharacterDetailsModel>(x => x.classType),
    value: model.classType,
    rules: [requiredRule]
  },
  {
    label: nameof<CharacterDetailsModel>(x => x.name),
    value: model.name,
    rules: [requiredRule]
  },
  {
    label: nameof<CharacterDetailsModel>(x => x.iLvl),
    value: model.iLvl,
    rules: [requiredRule, floatRule]
  }
];

const updateValidatorOptions = (model: CharacterDetailsModel) => [
  {
    label: nameof<CharacterDetailsModel>(x => x.iLvl),
    value: model.iLvl,
    rules: [requiredRule, floatRule]
  }
];

export {
  createValidatorOptions,
  updateValidatorOptions
};
