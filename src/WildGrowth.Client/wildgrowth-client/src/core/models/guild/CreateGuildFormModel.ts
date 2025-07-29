import { requiredRule } from "@/core/utils/validationUtil";
import { nameof } from "ts-simple-nameof";

type CreateGuildFormModel = {
  name: string;
}

export default CreateGuildFormModel;

export const initialCreateGuildFormModel: CreateGuildFormModel = {
  name: ''
};

const createGuildFormModelValidatorOptions = (model: CreateGuildFormModel) => [
  {
    label: nameof<CreateGuildFormModel>(x => x.name),
    value: model.name,
    rules: [requiredRule] // TODO: add min length
  }
];

export {
  createGuildFormModelValidatorOptions
};
