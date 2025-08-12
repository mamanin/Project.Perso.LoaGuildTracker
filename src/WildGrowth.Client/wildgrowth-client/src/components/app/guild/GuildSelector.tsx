import RegisterGuildDialog from "@/components/app/dialogs/RegisterGuildDialog.tsx";
import FormSelectField from "@/components/shared/FormSelectField.tsx";
import useFetchGuilds from "@/core/hooks/app/guild/fetchGuildsHook.ts";
import useDialogParent from "@/core/hooks/common/dialogParentHook.ts";
import useFieldTrigger from "@/core/hooks/common/fieldTriggerHook.ts";
import useSelectField from "@/core/hooks/shared/selectFieldHook.ts";
import GuildDialogRef from "@/core/models/guild/GuildDialogRef.ts";
import useGuildHandler from "@/core/stores/handlers/guildHandler.ts";
import { RootState } from "@/core/stores/store.ts";
import SettingsIcon from '@mui/icons-material/Settings';
import { Box, MenuItem } from "@mui/material";
import { useForm } from "react-hook-form";
import { useSelector } from "react-redux";

const GuildSelector = () => {
  const { dialogRef: registerGuildDialog, handleDialog: handleRegisterGuildDialog } = useDialogParent<GuildDialogRef>();
  const { isLoading, guildOptions, valueLabel, control } = useGuildSelector();

  return !isLoading && guildOptions && (
    <>
      <FormSelectField<{ guildId?: string }, string>
        name={"guildId"}
        control={control}
        options={guildOptions}
        valueLabel={valueLabel}
        placeholder={'Select a guild...'}
        size="small"
        actions={(
          <Box
            className="clickable icon-hover-shadow mb-[0.25rem]"
            onClick={handleRegisterGuildDialog}>
            <SettingsIcon
              fontSize="small"/>
          </Box>
        )}
        additionalItems={[
          <MenuItem
            key={'addGuild'}
            onClick={handleRegisterGuildDialog}>
            +
          </MenuItem>
        ]}
        style={{
          width: '16rem'
        }}/>

      <RegisterGuildDialog
        ref={registerGuildDialog}/>
    </>
  );
};

const useGuildSelector = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);

  const { control } = useForm<{ guildId?: string }>({
    defaultValues: {
      guildId: guildId
    }
  });

  const { isLoading } = useFetchGuilds();
  const { selectGuild } = useGuildHandler();

  const { valueLabel } = useSelectField<string>(guildId, guildOptions);

  useFieldTrigger("guildId", control, (data) => {
    if (!data) return;

    selectGuild(data);
  });

  return {
    isLoading,
    guildOptions,
    selectGuild,
    valueLabel,
    control
  };
};

export default GuildSelector;
