import * as yup from 'yup';
import type CreateGuildFormModel from '@/core/models/guild/CreateGuildFormModel.ts';
import { createGuildFormModelSchema } from '@/core/models/guild/CreateGuildFormModel.ts';
import type RegisterToGuildFormModel from '@/core/models/guild/RegisterToGuildFormModel.ts';
import { registerToGuildFormModelSchema } from '@/core/models/guild/RegisterToGuildFormModel.ts';

type CreateOrRegisterToGuildFormModel = CreateGuildFormModel &
  RegisterToGuildFormModel & {
    state: 'create' | 'register' | 'init';
  };

export default CreateOrRegisterToGuildFormModel;

export const initialCreateOrRegisterToGuildFormModel: CreateOrRegisterToGuildFormModel = {
  name: '',
  sharedCode: '',
  state: 'init',
};

export const createOrRegisterToGuildFormModelSchema: yup.ObjectSchema<CreateOrRegisterToGuildFormModel> =
  yup
    .object()
    .shape({
      name: yup
        .string()
        .default('')
        .when('state', {
          is: (state: string) => state === 'create',
          otherwise: schema =>
            schema.oneOf([
              '',
            ]),
          then: () => createGuildFormModelSchema.fields.name as yup.StringSchema, // NOSONAR
        }),
      sharedCode: yup
        .string()
        .default('')
        .when('state', {
          is: (state: string) => state === 'register',
          otherwise: schema =>
            schema.oneOf([
              '',
            ]),
          then: () => registerToGuildFormModelSchema.fields.sharedCode as yup.StringSchema, // NOSONAR
        }),
      state: yup
        .string()
        .oneOf([
          'create',
          'register',
          'init',
        ])
        .test(value => value !== 'init')
        .required(),
    })
    .required();
