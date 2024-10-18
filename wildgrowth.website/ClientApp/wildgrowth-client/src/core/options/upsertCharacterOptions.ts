import UpsertCharacterOptionsModel from '../models/roster/UpsertCharacterOptionsModel.ts';

const createCharacterOptions: UpsertCharacterOptionsModel = {
  isClassEditable: true,
  isNameEditable: true,
  isIlvlEditable: true,
};

const updateCharacterOptions: UpsertCharacterOptionsModel = {
  isClassEditable: false,
  isNameEditable: false,
  isIlvlEditable: true,
};

export const upsertCharacterOptions = {
  createCharacterOptions,
  updateCharacterOptions,
};
