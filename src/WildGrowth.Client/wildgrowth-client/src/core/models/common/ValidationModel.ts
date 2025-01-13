import ValidationRuleModel from "./ValidationRuleModel.ts";

type ValidationModel = {
  label: string;
  value: string;
  rules: ValidationRuleModel[];
}

export default ValidationModel;
