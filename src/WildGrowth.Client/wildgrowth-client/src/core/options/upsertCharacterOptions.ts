import UpsertCharacterOptionsModel from "@/core/models/roster/UpsertCharacterOptionsModel.ts";

const createCharacterOptions: UpsertCharacterOptionsModel = {
  isClassEditable: true,
  isNameEditable: true,
  isiLvlEditable: true
};

const updateCharacterOptions: UpsertCharacterOptionsModel = {
  isClassEditable: false,
  isNameEditable: false,
  isiLvlEditable: true
};

export const upsertCharacterOptions = {
  createCharacterOptions,
  updateCharacterOptions
};
