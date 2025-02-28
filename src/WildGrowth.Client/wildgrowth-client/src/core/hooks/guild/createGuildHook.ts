import { useCallback, useMemo } from "react";
import { guildService } from "../../services/guildService.ts";
import useActionHandler from "../common/handlerHook.ts";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import GuildDetailsModel from "../../models/guild/GuildDetailsModel.ts";
import { validateForm } from "../../utils/validationUtil.ts";
import CreateGuildFormModel, { createGuildFormModelValidatorOptions } from "../../models/guild/CreateGuildFormModel.ts";
import ActionHandlersModel from "../../models/common/ActionHandlersModel.ts";

const useCreateGuild = () => {
  const { registerGuild } = useGuildHandler();

  const validate = useCallback(
    (guild: CreateGuildFormModel) => validateForm(createGuildFormModelValidatorOptions(guild)),
    []
  );

  const handlers: ActionHandlersModel<[guild: CreateGuildFormModel], GuildDetailsModel> = useMemo(() => ({
    condition: (guild: CreateGuildFormModel) => validate(guild).isValid,
    onFulfilled: (guild: GuildDetailsModel) => registerGuild({
      label: guild.name,
      value: guild.id
    })
  }), [registerGuild, validate]);

  const { isLoading, execute } = useActionHandler(
    guildService.createGuild,
    handlers,
    false
  );
  
  return {
    isLoading,
    createGuild: execute,
    validate
  };
};

export default useCreateGuild;
