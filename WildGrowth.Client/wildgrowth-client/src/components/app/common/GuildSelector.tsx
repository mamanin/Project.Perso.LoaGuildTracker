import SelectInputField from "../../shared/SelectInputField.tsx";
import { useEffect, useState } from "react";
import { guildService } from "../../../core/services/guildService.ts";
import { ToSelectOptionsModel } from "../../../core/utils/mapperUtil.ts";
import { setGuild, setGuildOptions } from "../../../core/stores/features/trackerStateSlice.ts";
import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";

const GuildSelector = () => {
  const { guild, guildOptions } = useSelector((state: RootState) => state.trackerState);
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
    dispatch(setGuild(value));

  return !isLoading && (
    <SelectInputField<string>
      value={guild}
      options={guildOptions}
      setValueAction={selectHandler}
      placeholder={'Select a guild...'}/>
  );
};

export default GuildSelector;
