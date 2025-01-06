import RosterCharacterModel from '../models/config/RosterCharacterModel.ts';
import { baseService } from "./baseService.ts";
import CharacterDetailsModel from "../models/roster/CharacterDetailsModel.ts";

const baseServicePath = '/characters';

const getRosterCharacters = async () => {
  return await baseService.getRequest<RosterCharacterModel[]>(baseServicePath);
};

const createCharacter = async (character: CharacterDetailsModel) => {
  return await baseService.postRequest<RosterCharacterModel, CharacterDetailsModel>(baseServicePath, character);
};

const updateCharacter = async (id: string, character: CharacterDetailsModel) => {
  return await baseService.putRequest<RosterCharacterModel, CharacterDetailsModel>(`${baseServicePath}/${id}`, character);
};

export const characterService = {
  getRosterCharacters,
  createCharacter,
  updateCharacter
};
