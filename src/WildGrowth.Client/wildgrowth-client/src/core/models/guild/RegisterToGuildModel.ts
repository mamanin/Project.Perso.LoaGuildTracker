import { nameof } from "ts-simple-nameof";
import { requiredRule } from "../../utils/validationUtil.ts";

type RegisterToGuildModel = {
  code: string;
}

export default RegisterToGuildModel;

export const initialRegisterToGuildModel: RegisterToGuildModel = {
  code: ''
};

const registerToGuildValidatorOptions = (model: RegisterToGuildModel) => [
  {
    label: nameof<RegisterToGuildModel>(x => x.code),
    value: model.code,
    rules: [requiredRule] // TODO: add uuid rule
  }
];

export {
  registerToGuildValidatorOptions
};
