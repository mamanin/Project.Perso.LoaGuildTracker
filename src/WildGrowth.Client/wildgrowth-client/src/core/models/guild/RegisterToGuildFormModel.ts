import { nameof } from "ts-simple-nameof";
import { requiredRule } from "../../utils/validationUtil.ts";

type RegisterToGuildFormModel = {
  sharedCode: string;
}

export default RegisterToGuildFormModel;

export const initialRegisterToGuildFormModel: RegisterToGuildFormModel = {
  sharedCode: ''
};

const registerToGuildFormModelValidatorOptions = (model: RegisterToGuildFormModel) => [
  {
    label: nameof<RegisterToGuildFormModel>(x => x.sharedCode),
    value: model.sharedCode,
    rules: [requiredRule] // TODO: add uuid rule
  }
];

export {
  registerToGuildFormModelValidatorOptions
};
