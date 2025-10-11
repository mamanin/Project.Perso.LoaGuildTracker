import SettingsIcon from '@mui/icons-material/Settings';
import { Box, MenuItem } from '@mui/material';
import { useForm } from 'react-hook-form';
import { useSelector } from 'react-redux';
import RegisterGuildDialog from '@/components/app/dialogs/RegisterGuildDialog.tsx';
import FormSelectField from '@/components/shared/form/FormSelectField.tsx';
import useFetchGuilds from '@/core/hooks/app/guild/fetchGuildsHook.ts';
import useDialogParent from '@/core/hooks/common/dialogParentHook.ts';
import useFieldTrigger from '@/core/hooks/common/fieldTriggerHook.ts';
import useSelectField from '@/core/hooks/shared/selectFieldHook.ts';
import type GuildDialogRef from '@/core/models/guild/GuildDialogRef.ts';
import useGuildHandler from '@/core/stores/handlers/guildHandler.ts';
import type { RootState } from '@/core/stores/store.ts';

const GuildSelector = () => {
  const { dialogRef: registerGuildDialog, handleDialog: handleRegisterGuildDialog } =
    useDialogParent<GuildDialogRef>();
  const { isLoading, guildOptions, valueLabel, control } = useGuildSelector();

  return (
    !isLoading
    && guildOptions && (
      <>
        <FormSelectField<{ guildId?: string }, string>
          actions={
            <Box
              className='clickable icon-hover-shadow mb-[0.1rem]'
              onClick={handleRegisterGuildDialog}>
              <SettingsIcon fontSize='small' />
            </Box>
          }
          additionalItems={[
            <MenuItem key={'addGuild'} onClick={handleRegisterGuildDialog}>
              +
            </MenuItem>,
          ]}
          control={control}
          name={'guildId'}
          options={guildOptions}
          placeholder={'Select a guild...'}
          style={{ width: '16rem' }}
          valueLabel={valueLabel}
        />

        <RegisterGuildDialog ref={registerGuildDialog} />
      </>
    )
  );
};

const useGuildSelector = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);

  const { control } = useForm<{ guildId?: string }>({ defaultValues: { guildId: guildId } });

  const { isLoading } = useFetchGuilds();
  const { selectGuild } = useGuildHandler();

  const { current: currentGuild } = useSelectField<string>(guildId, guildOptions);

  useFieldTrigger('guildId', control, selectGuild);

  return { control, guildOptions, isLoading, selectGuild, valueLabel: currentGuild?.label ?? '' };
};

export default GuildSelector;
