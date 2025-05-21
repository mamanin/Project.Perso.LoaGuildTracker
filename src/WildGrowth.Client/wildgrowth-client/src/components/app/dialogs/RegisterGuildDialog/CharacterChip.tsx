import EntityChip from "../../../shared/EntityChip.tsx";
import CustomSvgIcon from "../../../shared/CustomSvgIcon.tsx";
import Loader from "../../../shared/Loader.tsx";
import RemoveIcon from "@mui/icons-material/Remove";
import colorConfig from "../../../../core/configs/colorConfig.ts";
import AddIcon from "@mui/icons-material/Add";
import CharacterDisplayModel from "../../../../core/models/roster/CharacterDisplayModel.ts";
import { useSelector } from "react-redux";
import { RootState } from "../../../../core/stores/store.ts";
import { useCallback, useMemo } from "react";
import useRegisterCharacterToGuild from "../../../../core/hooks/guild/registerCharacterToGuildHook.ts";
import useRemoveCharacterFromGuild from "../../../../core/hooks/guild/removeCharacterFromGuildHook.ts";

type CharacterChipProps = {
  guildId?: string;
  isActionEnable: boolean;
  isActionLoading: boolean;
  character: CharacterDisplayModel;
}

const CharacterChip = (props: CharacterChipProps) => {
  const { 
    isLoading, isCharacterInGuild, handleRegisterCharacterToGuild, handleRemoveCharacterFromGuild 
  } = useCharacterChip(props.character.id, props.guildId);
  
  return (
    <EntityChip
      key={props.character.id}
      label={props.character.name}
      variant={'h4'}
      prepends={(
        <CustomSvgIcon
          url={props.character.icon}/>
      )}
      actions={
        props.isActionEnable ? (
          props.isActionLoading || isLoading
            ? (
              <Loader
                size={18}
                isFitLoader/>
            ) : (
              isCharacterInGuild ? (
                <RemoveIcon
                  className={"clickable"}
                  sx={{ fill: `${colorConfig.colors.red} !important` }}
                  onClick={handleRemoveCharacterFromGuild}/>
              ) : (
                <AddIcon
                  className={"clickable"}
                  sx={{ fill: `${colorConfig.colors.green} !important` }}
                  onClick={handleRegisterCharacterToGuild}/>
              )
            )
        ) : undefined
      }/>
  );
}

const useCharacterChip = (characterId: string, guildId?: string) => {
  const { charactersInGuild } = useSelector((state: RootState) => state.guildState);
  
  const { isPending: isRegisterLoading, registerCharacterToGuild } = useRegisterCharacterToGuild();
  const { isPending: isRemoveLoading, removeCharacterFromGuild } = useRemoveCharacterFromGuild();
  
  const isCharacterInGuild = useMemo(
    () => charactersInGuild.includes(characterId), 
    [charactersInGuild, characterId]
  );
  
  const handleRegisterCharacterToGuild = useCallback(
    () => registerCharacterToGuild({ 
      guildId: guildId!, 
      character: { characterId: characterId }
    }), 
    [registerCharacterToGuild, guildId, characterId]
  );
  
  const handleRemoveCharacterFromGuild = useCallback(
    () => removeCharacterFromGuild({
        guildId: guildId!,
        characterId: characterId
      }), 
    [removeCharacterFromGuild, guildId, characterId]
  );
  
  return {
    isLoading: isRegisterLoading || isRemoveLoading,
    isCharacterInGuild,
    handleRegisterCharacterToGuild,
    handleRemoveCharacterFromGuild
  }
}

export default CharacterChip;
