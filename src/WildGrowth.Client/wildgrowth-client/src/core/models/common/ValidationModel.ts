import ValidationRuleModel from "@/core/models/common/ValidationRuleModel.ts";

type ValidationModel = {
  label: string;
  value: string;
  rules: ValidationRuleModel[];
}

export default ValidationModel;
