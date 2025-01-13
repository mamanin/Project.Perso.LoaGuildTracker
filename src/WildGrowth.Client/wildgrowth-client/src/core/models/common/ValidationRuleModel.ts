type ValidationRuleModel = {
  rule: (value: string) => boolean;
  errorMessage: string;
}

export default ValidationRuleModel;
