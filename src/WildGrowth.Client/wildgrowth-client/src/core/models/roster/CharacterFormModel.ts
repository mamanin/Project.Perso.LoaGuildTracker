import * as yup from 'yup';
import type UpsertCharacterOptionsModel from '@/core/models/roster/UpsertCharacterOptionsModel.ts';

type CharacterFormModel = {
  id?: string;
  classType: string;
  name: string;
  iLvl: string;
};

export default CharacterFormModel;

export const initialCharacterFormModel: CharacterFormModel = {
  classType: '',
  iLvl: '',
  name: '',
};

export const characterFormModelSchema: yup.ObjectSchema<CharacterFormModel> = yup
  .object()
  .shape({
    classType: yup.string().required(),
    id: yup.string().optional(),
    iLvl: yup
      .string()
      .required()
      .matches(/^\d+(\.\d+)?$/, 'The iLvl must be a valid number'),
    name: yup
      .string()
      .required()
      .matches(/^[a-zA-Z]+$/, 'The name must contain only letters'),
  })
  .required();

export const createCharacterOptions: UpsertCharacterOptionsModel = {
  isClassEditable: true,
  isiLvlEditable: true,
  isNameEditable: true,
};

export const updateCharacterOptions: UpsertCharacterOptionsModel = {
  isClassEditable: false,
  isiLvlEditable: true,
  isNameEditable: false,
};
