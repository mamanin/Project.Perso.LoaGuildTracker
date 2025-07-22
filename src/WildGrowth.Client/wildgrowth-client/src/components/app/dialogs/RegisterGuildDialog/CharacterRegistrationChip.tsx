import EntityChip from "../../../shared/EntityChip.tsx";
import CustomSvgIcon from "../../../shared/CustomSvgIcon.tsx";
import RemoveIcon from "@mui/icons-material/Remove";
import colorConfig from "../../../../core/configs/colorConfig.ts";
import AddIcon from "@mui/icons-material/Add";
import CharacterDisplayModel from "../../../../core/models/roster/CharacterDisplayModel.ts";
import useRegisterCharacterToGuild from "../../../../core/hooks/guild/registerCharacterToGuildHook.ts";
import useRemoveCharacterFromGuild from "../../../../core/hooks/guild/removeCharacterFromGuildHook.ts";
import { useCallback, useContext } from "react";
import GuildDetailsModelContext from "../../../../core/contexts/GuildDetailsModelContext.tsx";

type CharacterRegistrationChipProps = {
  character: CharacterDisplayModel;
  registrationState: "registered" | "unregistered" | "hidden";
  registrationsHandler: (handlerState: "add" | "remove", id: string) => void;
}

const CharacterRegistrationChip = (props: CharacterRegistrationChipProps) => {
  const {
    isLoading, handleRegistration
  } = useCharacterRegistrationChip(props.character.id, props.registrationsHandler);

  return (
    <EntityChip
      key={props.character.id}
      label={props.character.name}
      variant={'h4'}
      prepends={(
        <CustomSvgIcon
          url={props.character.icon}/>
      )}
      actions={({
        "registered": (
          <RemoveIcon
            className={!isLoading ? "clickable" : "disable"}
            onClick={() => !isLoading ? handleRegistration("remove") : undefined}
            sx={{
              fill: `${colorConfig.colors.red} !important`
            }}/>
        ),
        "unregistered": (
          <AddIcon
            className={!isLoading ? "clickable" : "disable"}
            onClick={() => !isLoading ? handleRegistration("add") : undefined}
            sx={{
              fill: `${colorConfig.colors.green} !important`
            }}/>
        ),
        "hidden": undefined
      })[props.registrationState]
      }/>
  );
};

const useCharacterRegistrationChip = (characterId: string, registrationsHandler: (handlerState: "add" | "remove", id: string) => void) => {
  const guildDetailsModel = useContext(GuildDetailsModelContext)!;

  const {
    isPending: isRegisterLoading, registerCharacterToGuild
  } = useRegisterCharacterToGuild(() => registrationsHandler("add", characterId));

  const {
    isPending: isRemoveLoading, removeCharacterFromGuild
  } = useRemoveCharacterFromGuild(() => registrationsHandler("remove", characterId));

  const handleRegistration = useCallback(
    (handlerState: "add" | "remove") => ({
      "add": () => registerCharacterToGuild({
        guildId: guildDetailsModel.id,
        character: { characterId: characterId }
      }),
      "remove": () => removeCharacterFromGuild({
        guildId: guildDetailsModel.id,
        characterId: characterId
      })
    })[handlerState](),
    [characterId, guildDetailsModel.id, registerCharacterToGuild, removeCharacterFromGuild]
  );

  return {
    isLoading: (isRegisterLoading || isRemoveLoading),
    handleRegistration
  };
};

export default CharacterRegistrationChip;
