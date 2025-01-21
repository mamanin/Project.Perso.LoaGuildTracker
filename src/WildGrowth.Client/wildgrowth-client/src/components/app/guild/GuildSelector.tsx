import SelectInputField from "../../shared/SelectInputField.tsx";
import { useEffect, useRef, useState } from "react";
import { guildService } from "../../../core/services/guildService.ts";
import { ToSelectOptionsModel } from "../../../core/utils/mapperUtil.ts";
import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { setGuildOptions } from "../../../core/stores/features/guildStateSlice.ts";
import RegisterGuildDialog, { RegisterGuildDialogRef } from "../dialogs/RegisterGuildDialog.tsx";
import { Box, MenuItem } from "@mui/material";
import SettingsIcon from '@mui/icons-material/Settings';
import zIndexConfig from "../../../core/configs/zIndexConfig.ts";
import useGuildHandler from "../../../core/stores/handlers/guildHandler.ts";

const GuildSelector = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);
  const registerGuildDialog = useRef<RegisterGuildDialogRef>();
  const dispatch = useDispatch();
  const { selectGuild } = useGuildHandler();

  const [isLoading, setIsLoading] = useState<boolean>(true);

  const currentGuild = guildOptions.find(g => g.value === guildId);

  useEffect(() => {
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

  const selectHandler = (value: string | undefined) =>
    selectGuild(value ?? null);

  return !isLoading && (
    <>
      <SelectInputField<string>
        value={guildId ?? undefined}
        options={guildOptions}
        setValueAction={selectHandler}
        placeholder={'Select a guild...'}
        actions={(
          <Box
            className="clickable icon-hover-shadow flex justify-center ml-3"
            onClick={handleRegisterGuildDialog}>
            <SettingsIcon
              fontSize="small"/>
          </Box>
        )}
        additionalItems={[
          <MenuItem
            key={'addGuild'}
            onClick={handleRegisterGuildDialog}
            sx={{
              zIndex: zIndexConfig.frontChild
            }}>
            +
          </MenuItem>
        ]}
        style={{
          width: '16rem'
        }}/>

      <RegisterGuildDialog
        ref={registerGuildDialog}
        isNew={currentGuild === undefined}
        selectedGuild={currentGuild}
        setSelectedGuild={option => selectHandler(option.value)}/>
    </>
  );
};

export default GuildSelector;
