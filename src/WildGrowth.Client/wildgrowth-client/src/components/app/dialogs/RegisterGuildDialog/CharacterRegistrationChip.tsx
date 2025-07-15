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
  handleRegistration: (handlerState: "add" | "remove", id: string) => void;
}

const CharacterRegistrationChip = (props: CharacterRegistrationChipProps) => {
  const { isLoading, handleRegistration } = useCharacterRegistrationChip(props);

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

const useCharacterRegistrationChip = (props: CharacterRegistrationChipProps) => {
  const guildDetailsModel = useContext(GuildDetailsModelContext)!;

  const { isPending: isRegisterLoading, registerCharacterToGuild } = useRegisterCharacterToGuild(
    () => props.handleRegistration("add", props.character.id));
  const { isPending: isRemoveLoading, removeCharacterFromGuild } = useRemoveCharacterFromGuild(
    () => props.handleRegistration("remove", props.character.id));

  const handleRegistration = useCallback(
    (handlerState: "add" | "remove") => ({
      "add": () => registerCharacterToGuild({
        guildId: guildDetailsModel.id,
        character: { characterId: props.character.id }
      }),
      "remove": () => removeCharacterFromGuild({
        guildId: guildDetailsModel.id,
        characterId: props.character.id
      })
    })[handlerState](),
    [props.character.id, guildDetailsModel.id, registerCharacterToGuild, removeCharacterFromGuild]
  );

  return {
    isLoading: (isRegisterLoading || isRemoveLoading),
    handleRegistration
  };
};

export default CharacterRegistrationChip;
