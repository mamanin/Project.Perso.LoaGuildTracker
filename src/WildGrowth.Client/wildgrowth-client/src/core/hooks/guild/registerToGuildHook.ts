import { useCallback, useMemo } from "react";
import RegisterToGuildFormModel, { registerToGuildFormModelValidatorOptions } from "../../models/guild/RegisterToGuildFormModel.ts";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import useActionHandler from "../common/handlerHook.ts";
import { guildService } from "../../services/guildService.ts";
import GuildDetailsModel from "../../models/guild/GuildDetailsModel.ts";
import { validateForm } from "../../utils/validationUtil.ts";
import ActionHandlersModel from "../../models/common/ActionHandlersModel.ts";

const useRegisterToGuild = () => {
  const { registerGuild } = useGuildHandler();

  const validate = useCallback(
    (guild: RegisterToGuildFormModel) => validateForm(registerToGuildFormModelValidatorOptions(guild)),
    []
  );

  const handlers: ActionHandlersModel<[guild: RegisterToGuildFormModel], GuildDetailsModel> = useMemo(() => ({
    condition: (guild: RegisterToGuildFormModel) => validate(guild).isValid,
    onFulfilled: (guild: GuildDetailsModel) => registerGuild({
      label: guild.name,
      value: guild.id
    })
  }), [registerGuild, validate]);

  const { isLoading, execute } = useActionHandler(
    guildService.registerToGuild, 
    handlers,
    false
  );

  return {
    isLoading,
    registerToGuild: execute,
    validate
  };
};

export default useRegisterToGuild;
