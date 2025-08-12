import DictionaryItemModel from "@/core/models/common/DictionaryItemModel.ts";
import PubSubConnexionModel from "@/core/models/common/pubsub/PubSubConnexionModel.ts";
import CreateGuildFormModel from "@/core/models/guild/CreateGuildFormModel.ts";
import GuildDetailsModel from "@/core/models/guild/GuildDetailsModel.ts";
import RegisterToGuildFormModel from "@/core/models/guild/RegisterToGuildFormModel.ts";
import CharacterRegisterToGuildModel from "@/core/models/roster/CharacterRegisterToGuildModel.ts";
import UserTrackerModel from "@/core/models/tracker/UserTrackerModel.ts";
import { baseService } from "@/core/services/abstractions/baseService.ts";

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
