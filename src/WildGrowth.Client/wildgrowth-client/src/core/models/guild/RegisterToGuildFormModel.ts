import * as yup from 'yup';

type RegisterToGuildFormModel = {
  sharedCode: string;
};

export default RegisterToGuildFormModel;

export const registerToGuildFormModelSchema: yup.ObjectSchema<RegisterToGuildFormModel> = yup
  .object()
  .shape({
    sharedCode: yup.string().trim().uuid('The shared code must be a valid UUID').required(),
  });
