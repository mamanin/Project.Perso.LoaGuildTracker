import SelectInputField from "../../shared/SelectInputField.tsx";
import { useEffect, useRef, useState } from "react";
import { guildService } from "../../../core/services/guildService.ts";
import { ToSelectOptionsModel } from "../../../core/utils/mapperUtil.ts";
import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { setGuildId, setGuildOptions } from "../../../core/stores/features/commonStateSlice.ts";
import RegisterGuildDialog, { RegisterGuildDialogRef } from "../dialogs/RegisterGuildDialog.tsx";
import { MenuItem } from "@mui/material";
import zIndexConfig from "../../../core/configs/zIndexConfig.ts";

const GuildSelector = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.commonState);
  const dispatch = useDispatch();
  const registerGuildDialog = useRef<RegisterGuildDialogRef>();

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

  const handleRegisterGuildDialog = () =>
    registerGuildDialog.current!.openDialog();

  const selectHandler = (value: string) =>
    dispatch(setGuildId(value));

  return !isLoading && (
    <>
      <SelectInputField<string>
        value={guildId ?? undefined}
        options={guildOptions}
        setValueAction={selectHandler}
        placeholder={'Select a guild...'}
        additionalItems={[
          <MenuItem
            key={'addGuild'}
            onClick={handleRegisterGuildDialog}
            sx={{
              zIndex: zIndexConfig.frontChild
            }}>
            +
          </MenuItem>
        ]}/>

      <RegisterGuildDialog
        ref={registerGuildDialog}/>
    </>
  );
};

export default GuildSelector;
