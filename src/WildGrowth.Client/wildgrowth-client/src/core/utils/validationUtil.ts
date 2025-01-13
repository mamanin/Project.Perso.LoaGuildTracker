import ValidationModel from "../models/common/ValidationModel.ts";
import ValidationRuleModel from "../models/common/ValidationRuleModel.ts";
import ValidationResultModel from "../models/common/ValidationResultModel.ts";
import { stringFormat } from "./stringUtil.ts";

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
