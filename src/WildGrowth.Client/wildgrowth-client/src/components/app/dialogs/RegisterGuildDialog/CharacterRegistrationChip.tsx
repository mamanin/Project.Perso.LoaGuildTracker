import AddIcon from '@mui/icons-material/Add';
import RemoveIcon from '@mui/icons-material/Remove';
import { useContext } from 'react';
import GuildDetailsModelContext from '@/components/app/contexts/GuildDetailsModelContext.tsx';
import CustomSvgIcon from '@/components/shared/CustomSvgIcon.tsx';
import EntityChip from '@/components/shared/EntityChip.tsx';
import colorConfig from '@/core/configs/colorConfig.ts';
import useRegisterCharacterToGuild from '@/core/hooks/app/guild/registerCharacterToGuildHook.ts';
import useRemoveCharacterFromGuild from '@/core/hooks/app/guild/removeCharacterFromGuildHook.ts';
import type CharacterDisplayModel from '@/core/models/roster/CharacterDisplayModel.ts';

type CharacterRegistrationChipProps = {
  character: CharacterDisplayModel;
  registrationState: 'registered' | 'unregistered' | 'hidden';
  registrationsHandler: (handlerState: 'add' | 'remove', id: string) => void;
};

const CharacterRegistrationChip = (props: CharacterRegistrationChipProps) => {
  const { isLoading, handleRegistration } = useCharacterRegistrationChip(
    props.character.id,
    props.registrationsHandler,
  );

  return (
    <EntityChip
      actions={
        {
          hidden: undefined,
          registered: (
            <RemoveIcon
              className={!isLoading ? 'clickable' : 'disable'}
              onClick={() => (!isLoading ? handleRegistration('remove') : undefined)}
              sx={{ fill: `${colorConfig.colors.red} !important` }}
            />
          ),
          unregistered: (
            <AddIcon
              className={!isLoading ? 'clickable' : 'disable'}
              onClick={() => (!isLoading ? handleRegistration('add') : undefined)}
              sx={{ fill: `${colorConfig.colors.green} !important` }}
            />
          ),
        }[props.registrationState]
      }
      key={props.character.id}
      label={props.character.name}
      prepends={<CustomSvgIcon url={props.character.icon} />}
      variant={'h4'}
    />
  );
};

const useCharacterRegistrationChip = (
  characterId: string,
  registrationsHandler: (handlerState: 'add' | 'remove', id: string) => void,
) => {
  const guildDetailsModel = useContext(GuildDetailsModelContext);

  const { isPending: isRegisterLoading, registerCharacterToGuild } = useRegisterCharacterToGuild(
    () => registrationsHandler('add', characterId),
  );

  const { isPending: isRemoveLoading, removeCharacterFromGuild } = useRemoveCharacterFromGuild(() =>
    registrationsHandler('remove', characterId),
  );

  const handleRegistration = (handlerState: 'add' | 'remove') =>
    guildDetailsModel
    && {
      add: () =>
        registerCharacterToGuild({
          character: { characterId: characterId },
          guildId: guildDetailsModel.id,
        }),
      remove: () =>
        removeCharacterFromGuild({ characterId: characterId, guildId: guildDetailsModel.id }),
    }[handlerState]();

  return { handleRegistration, isLoading: isRegisterLoading || isRemoveLoading };
};

export default CharacterRegistrationChip;
