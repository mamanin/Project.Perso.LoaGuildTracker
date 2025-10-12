import type DictionaryItemModel from '@/core/models/common/DictionaryItemModel.ts';
import type PubSubConnexionModel from '@/core/models/common/pubsub/PubSubConnexionModel.ts';
import type CreateGuildFormModel from '@/core/models/guild/CreateGuildFormModel.ts';
import type GuildDetailsModel from '@/core/models/guild/GuildDetailsModel.ts';
import type RegisterToGuildFormModel from '@/core/models/guild/RegisterToGuildFormModel.ts';
import type CharacterRegisterToGuildModel from '@/core/models/roster/CharacterRegisterToGuildModel.ts';
import type UserTrackerModel from '@/core/models/tracker/UserTrackerModel.ts';
import { baseService } from '@/core/services/abstractions/baseService.ts';

const baseServicePath = '/guilds';

const getGuilds = async () => {
  return await baseService.getRequest<DictionaryItemModel<string>>(baseServicePath);
};

const getGuildUserCharacters = async (guildId: string) => {
  return await baseService.getRequest<DictionaryItemModel<string>>(
    `${baseServicePath}/${guildId}/characters`,
  );
};

const getGuildTrackers = async (guildId: string) => {
  return await baseService.getRequest<UserTrackerModel[]>(`${baseServicePath}/${guildId}/trackers`);
};

const getGuildLiveTrackersConnexion = async (guildId: string) => {
  return await baseService.getRequest<PubSubConnexionModel>(
    `${baseServicePath}/${guildId}/pubsub/token`,
  );
};

const createGuild = async (guild: CreateGuildFormModel) => {
  return await baseService.postRequest<GuildDetailsModel, CreateGuildFormModel>(
    baseServicePath,
    guild,
  );
};

const registerToGuild = async (registerToGuild: RegisterToGuildFormModel) => {
  return await baseService.postRequest<GuildDetailsModel, RegisterToGuildFormModel>(
    `${baseServicePath}/register`,
    registerToGuild,
  );
};

const registerCharacterToGuild = async (props: {
  guildId: string;
  character: CharacterRegisterToGuildModel;
}) => {
  return await baseService.postRequest<GuildDetailsModel, CharacterRegisterToGuildModel>(
    `${baseServicePath}/${props.guildId}/register`,
    props.character,
  );
};

const removeCharacterFromGuild = async (props: { guildId: string; characterId: string }) => {
  await baseService.deleteRequest(
    `${baseServicePath}/${props.guildId}/characters/${props.characterId}`,
  );
};

export const guildService = {
  createGuild,
  getGuildLiveTrackersConnexion,
  getGuilds,
  getGuildTrackers,
  getGuildUserCharacters,
  registerCharacterToGuild,
  registerToGuild,
  removeCharacterFromGuild,
};
