import { Box } from "@mui/material";
import sizeConfig from "../../../../core/configs/sizeConfig.ts";
import Loader from "../../../shared/Loader.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../../core/stores/store.ts";
import useFetchGuildUserCharacters from "../../../../core/hooks/guild/fetchGuildUserCharactersHook.ts";
import GuildDetailsModel from "../../../../core/models/guild/GuildDetailsModel.ts";
import useFetchRoster from "../../../../core/hooks/roster/fetchRosterHook.ts";
import RegisterGuildDialogCharacterShips from "./RegisterGuildDialog.CharacterShips.tsx";

type RegisterGuildDialogCharactersSideProps = {
  isNew: boolean;
  selectedGuildDetails: GuildDetailsModel | undefined;
}

const RegisterGuildDialogCharactersSide = (props: RegisterGuildDialogCharactersSideProps) => {
  const {
    rosterCharacters, isRosterLoading, isCharactersInGuildLoading
  } = useRegisterGuildDialogCharactersSide(props.isNew ?? false, props.selectedGuildDetails?.id);
  
  return (
    <Box
      className={"h-full hidden-auto-scroll flex-1 flex flex-col gap-2"}
      sx={{
        minWidth: sizeConfig.dialogs.guild.panel.width
      }}>
      {
        isRosterLoading ? (
          <Loader/>
        ) : rosterCharacters && rosterCharacters.map((character) => (
          <RegisterGuildDialogCharacterShips
            key={character.id}
            guildId={props.selectedGuildDetails?.id} 
            isActionEnable={!props.isNew}
            isActionLoading={isCharactersInGuildLoading}
            character={character} />
        ))
      }
    </Box>
  )
}

const useRegisterGuildDialogCharactersSide = (isNew: boolean, guildId: string | undefined) => {
  const { rosterCharacters } = useSelector((state: RootState) => state.rosterState);

  const { isLoading: isRosterLoading } = useFetchRoster();
  const { isLoading: isCharactersInGuildLoading } = useFetchGuildUserCharacters(isNew ? undefined : guildId);

  return {
    isRosterLoading,
    isCharactersInGuildLoading,
    rosterCharacters,
  }
}

export default RegisterGuildDialogCharactersSide;
