import { Box } from '@mui/material';
import { type ForwardedRef, forwardRef, useEffect, useState } from 'react';
import { useSelector } from 'react-redux';
import GuildDetailsModelContext from '@/components/app/contexts/GuildDetailsModelContext.tsx';
import CharactersSide from '@/components/app/dialogs/RegisterGuildDialog/CharactersSide.tsx';
import GuildsSide from '@/components/app/dialogs/RegisterGuildDialog/GuildsSide.tsx';
import BaseDialog from '@/components/shared/BaseDialog.tsx';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import useDialog from '@/core/hooks/common/dialogHook.ts';
import useSelectField from '@/core/hooks/shared/selectFieldHook.ts';
import type GuildDetailsModel from '@/core/models/guild/GuildDetailsModel.ts';
import type GuildDialogRef from '@/core/models/guild/GuildDialogRef.ts';
import type { RootState } from '@/core/stores/store.ts';

const RegisterGuildDialog = forwardRef((_props, ref: ForwardedRef<GuildDialogRef | undefined>) => {
  const { isOpen, setIsOpen } = useDialog(ref);
  const { dialogState, selectedGuildDetails } = useGuildsDialog(isOpen);

  return (
    <BaseDialog
      height={sizeConfig.dialogs.guild.height}
      hideActions
      hideTitle
      state={isOpen}
      stateAction={setIsOpen}
      width={sizeConfig.dialogs.guild.width}>
      <GuildDetailsModelContext value={selectedGuildDetails}>
        {isOpen && (
          <Box className={'flex h-full flex-wrap gap-x-8 gap-y-4 overflow-hidden'}>
            <GuildsSide dialogState={dialogState} />

            <CharactersSide dialogState={dialogState} />
          </Box>
        )}
      </GuildDetailsModelContext>
    </BaseDialog>
  );
});

const useGuildsDialog = (isOpen: boolean) => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);

  const [dialogState, setDialogState] = useState<'create' | 'update'>('create');
  const [selectedGuildDetails, setSelectedGuildDetails] = useState<GuildDetailsModel | undefined>(
    undefined,
  );

  const { current: currentGuild } = useSelectField<string>(guildId, guildOptions);

  useEffect(() => setDialogState(currentGuild ? 'update' : 'create'), [currentGuild]);

  useEffect(() => {
    if (!isOpen) return;

    // TODO: fetch guild details
    setSelectedGuildDetails(
      currentGuild ? { id: currentGuild.value, name: currentGuild.label } : undefined,
    );
  }, [isOpen, currentGuild]);

  return { dialogState, selectedGuildDetails };
};

export default RegisterGuildDialog;
