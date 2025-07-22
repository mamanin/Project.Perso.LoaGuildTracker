import { baseService } from "./abstractions/baseService.ts";
import UserTrackerModel from "../models/tracker/UserTrackerModel.ts";
import DictionaryItemModel from "../models/common/DictionaryItemModel.ts";
import GuildDetailsModel from "../models/guild/GuildDetailsModel.ts";
import CreateGuildFormModel from "../models/guild/CreateGuildFormModel.ts";
import RegisterToGuildFormModel from "../models/guild/RegisterToGuildFormModel.ts";
import CharacterRegisterToGuildModel from "../models/roster/CharacterRegisterToGuildModel.ts";
import PubSubConnexionModel from "../models/common/PubSubConnexionModel.ts";

const baseServicePath = '/guilds';

const getGuilds = async () => {
  return await baseService.getRequest<DictionaryItemModel<string>>(baseServicePath);
};

const getGuildUserCharacters = async (guildId: string) => {
  return await baseService.getRequest<DictionaryItemModel<string>>(`${baseServicePath}/${guildId}/characters`);
};

const getGuildTrackers = async (guildId: string) => {
  return await baseService.getRequest<UserTrackerModel[]>(`${baseServicePath}/${guildId}/trackers`);
};

const getGuildLiveTrackersConnexion = async (guildId: string) => {
  return await baseService.getRequest<PubSubConnexionModel>(`${baseServicePath}/${guildId}/pubsub/token`);
};

const createGuild = async (guild: CreateGuildFormModel) => {
  return await baseService.postRequest<GuildDetailsModel, CreateGuildFormModel>(baseServicePath, guild);
};

const registerToGuild = async (registerToGuild: RegisterToGuildFormModel) => {
  return await baseService.postRequest<GuildDetailsModel, RegisterToGuildFormModel>(`${baseServicePath}/register`, registerToGuild);
};

const registerCharacterToGuild = async (props: { guildId: string, character: CharacterRegisterToGuildModel }) => {
  return await baseService.postRequest<GuildDetailsModel, CharacterRegisterToGuildModel>(`${baseServicePath}/${props.guildId}/register`, props.character);
};

const removeCharacterFromGuild = async (props: { guildId: string, characterId: string }) => {
  await baseService.deleteRequest(`${baseServicePath}/${props.guildId}/characters/${props.characterId}`);
};

export const guildService = {
  getGuilds,
  getGuildUserCharacters,
  getGuildTrackers,
  getGuildLiveTrackersConnexion,
  createGuild,
  registerToGuild,
  registerCharacterToGuild,
  removeCharacterFromGuild
};
