import { nameof } from "ts-simple-nameof";
import { requiredRule } from "../../utils/validationUtil.ts";

type CreateGuildModel = {
  name: string;
}

export default CreateGuildModel;

export const initialCreateGuildModel: CreateGuildModel = {
  name: ''
};

const createGuildValidatorOptions = (model: CreateGuildModel) => [
  {
    label: nameof<CreateGuildModel>(x => x.name),
    value: model.name,
    rules: [requiredRule] // TODO: add min length
  }
];

export {
  createGuildValidatorOptions
};
