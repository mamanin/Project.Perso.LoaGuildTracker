import { nameof } from "ts-simple-nameof";
import { requiredRule } from "../../utils/validationUtil.ts";

type RegisterToGuildModel = {
  sharedCode: string;
}

export default RegisterToGuildModel;

export const initialRegisterToGuildModel: RegisterToGuildModel = {
  sharedCode: ''
};

const registerToGuildValidatorOptions = (model: RegisterToGuildModel) => [
  {
    label: nameof<RegisterToGuildModel>(x => x.sharedCode),
    value: model.sharedCode,
    rules: [requiredRule] // TODO: add uuid rule
  }
];

export {
  registerToGuildValidatorOptions
};
