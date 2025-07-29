import { requiredRule } from "@/core/utils/validationUtil.ts";
import { nameof } from "ts-simple-nameof";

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
