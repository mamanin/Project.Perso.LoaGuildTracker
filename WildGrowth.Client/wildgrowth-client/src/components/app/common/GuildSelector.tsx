import SelectInputField from "../../shared/SelectInputField.tsx";
import { useEffect, useState } from "react";
import { guildService } from "../../../core/services/guildService.ts";
import { ToSelectOptionsModel } from "../../../core/utils/mapperUtil.ts";
import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { setGuildId, setGuildOptions } from "../../../core/stores/features/commonStateSlice.ts";

const GuildSelector = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.commonState);
  const dispatch = useDispatch();

  const [isLoading, setIsLoading] = useState<boolean>(true);

  useEffect(() => {
    // TODO: ??
    if (guildOptions.length > 0) {
      setIsLoading(false);
      return;
    }

    guildService
      .getGuilds()
      .then(guilds =>
        dispatch(setGuildOptions(ToSelectOptionsModel(guilds))))
      .finally(() => setIsLoading(false));

    return () => setIsLoading(true);
  }, []);

  const selectHandler = (value: string) =>
    dispatch(setGuildId(value));

  return !isLoading && (
    <SelectInputField<string>
      value={guildId}
      options={guildOptions}
      setValueAction={selectHandler}
      placeholder={'Select a guild...'}/>
  );
};

export default GuildSelector;
