import ValidationModel from "@/core/models/common/ValidationModel.ts";
import ValidationResultModel from "@/core/models/common/ValidationResultModel.ts";
import ValidationRuleModel from "@/core/models/common/ValidationRuleModel.ts";
import { stringFormat } from "@/core/utils/stringUtil.ts";

export const validateForm = (validations: ValidationModel[]): ValidationResultModel => {
  const errors: string[] = [];

  validations.forEach((validation) => {
    validation.rules.forEach((rule) => {
      if (!rule.rule(validation.value))
        errors.push(stringFormat(rule.errorMessage, validation.label));
    });
  });

  return {
    isValid: errors.length === 0,
    errors: errors
  };
};

export const requiredRule: ValidationRuleModel = {
  rule: (value: string) => value.trim().length > 0,
  errorMessage: 'The {0} is required.'
};

export const floatRule: ValidationRuleModel = {
  rule: (value: string) => !isNaN(parseFloat(value)),
  errorMessage: 'The {0} must be a number.'
};
