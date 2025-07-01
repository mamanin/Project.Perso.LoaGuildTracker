import { nameof } from "ts-simple-nameof";
import { floatRule, requiredRule } from "../../utils/validationUtil.ts";

type CharacterFormModel = {
  id?: string;
  classType: string;
  name: string;
  iLvl: string;
  image?: string;
  icon?: string;
}
export default CharacterFormModel;

export const initialCharacterFormModel: CharacterFormModel = {
  classType: '',
  name: '',
  iLvl: '',
  image: undefined,
  icon: undefined
};

const createCharacterFormModelValidatorOptions = (model: CharacterFormModel) => [
  {
    label: nameof<CharacterFormModel>(x => x.classType),
    value: model.classType,
    rules: [requiredRule]
  },
  {
    label: nameof<CharacterFormModel>(x => x.name),
    value: model.name,
    rules: [requiredRule] // TODO: only allow valid [a-zA-Z]characters
  },
  {
    label: nameof<CharacterFormModel>(x => x.iLvl),
    value: model.iLvl,
    rules: [requiredRule, floatRule]
  }
];

const updateCharacterFormModelValidatorOptions = (model: CharacterFormModel) => [
  {
    label: nameof<CharacterFormModel>(x => x.iLvl),
    value: model.iLvl,
    rules: [requiredRule, floatRule]
  }
];

export {
  createCharacterFormModelValidatorOptions,
  updateCharacterFormModelValidatorOptions
};
