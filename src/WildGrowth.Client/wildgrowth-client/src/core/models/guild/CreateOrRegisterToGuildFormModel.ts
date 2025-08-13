import CreateGuildFormModel, { createGuildFormModelSchema } from "@/core/models/guild/CreateGuildFormModel.ts";
import RegisterToGuildFormModel, { registerToGuildFormModelSchema } from "@/core/models/guild/RegisterToGuildFormModel.ts";
import * as yup from "yup";

type CreateOrRegisterToGuildFormModel = CreateGuildFormModel & RegisterToGuildFormModel & {
  state: "create" | "register" | "init";
}

export default CreateOrRegisterToGuildFormModel;

export const initialCreateOrRegisterToGuildFormModel: CreateOrRegisterToGuildFormModel = {
  state: "init",
  name: '',
  sharedCode: ''
};

export const createOrRegisterToGuildFormModelSchema = yup
  .object()
  .shape({
    state: yup
      .string()
      .oneOf(["create", "register", "init"])
      .test((value) => value !== "init")
      .required(),
    name: yup
      .string()
      .default('')
      .when(
        "state",
        {
          is: (state: string) => state === "create",
          then: () => createGuildFormModelSchema.fields.name as yup.StringSchema,
          otherwise: (schema) => schema.oneOf([""])
        }),
    sharedCode: yup
      .string()
      .default('')
      .when(
        "state",
        {
          is: (state: string) => state === "register",
          then: () => registerToGuildFormModelSchema.fields.sharedCode as yup.StringSchema,
          otherwise: (schema) => schema.oneOf([""])
        })
  })
  .required();
