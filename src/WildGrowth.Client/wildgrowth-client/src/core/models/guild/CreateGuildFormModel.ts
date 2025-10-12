import * as yup from 'yup';

type CreateGuildFormModel = {
  name: string;
};

export default CreateGuildFormModel;

export const createGuildFormModelSchema: yup.ObjectSchema<CreateGuildFormModel> = yup
  .object()
  .shape({
    name: yup
      .string()
      .trim()
      .min(5, 'The guild name must be at least 5 characters long')
      .required(),
  });
