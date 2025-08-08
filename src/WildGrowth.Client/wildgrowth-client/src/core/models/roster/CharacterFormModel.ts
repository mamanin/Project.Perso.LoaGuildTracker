import * as yup from 'yup';

type CharacterFormModel = {
  id?: string;
  classType: string;
  name: string;
  iLvl: string;
}

export default CharacterFormModel;

export const initialCharacterFormModel: CharacterFormModel = {
  classType: '',
  name: '',
  iLvl: ''
};

export const characterFormModelSchema = yup
  .object()
  .shape({
    classType: yup
      .string()
      .required(),
    name: yup
      .string()
      .required()
      .matches(/^[a-zA-Z]+$/, 'The name must contain only letters'),
    iLvl: yup
      .string()
      .required()
      .matches(/^\d+(\.\d+)?$/, 'The iLvl must be a valid number')
  })
  .required();
