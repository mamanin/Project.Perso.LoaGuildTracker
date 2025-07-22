import { Box } from "@mui/material";
import sizeConfig from "../../../../core/configs/sizeConfig.ts";
import Loader from "../../../shared/Loader.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../../core/stores/store.ts";
import useFetchCharacterGuildRegistrations from "../../../../core/hooks/guild/fetchCharactersInGuildHook.ts";
import useFetchRoster from "../../../../core/hooks/roster/fetchRosterHook.ts";
import CharacterRegistrationChip from "./CharacterRegistrationChip.tsx";
import { useCallback, useContext, useEffect, useState } from "react";
import GuildDetailsModelContext from "../../../../core/contexts/GuildDetailsModelContext.tsx";

type CharactersSideProps = {
  dialogState: "create" | "update";
}

const CharactersSide = (props: CharactersSideProps) => {
  const {
    isLoading, roster, getRegistrationState, registrationsHandler
  } = useRegisterGuildDialogCharactersSide(props.dialogState);

  return (
    <Box
      className={"h-full hidden-auto-scroll flex-1 flex flex-col gap-2"}
      sx={{
        minWidth: sizeConfig.dialogs.guild.panel.width
      }}>
      {
        isLoading ? (
          <Loader/>
        ) : roster && roster.map((character) => (
          <CharacterRegistrationChip
            key={character.id}
            character={character}
            registrationState={getRegistrationState(character.id)}
            registrationsHandler={registrationsHandler}/>
        ))
      }
    </Box>
  );
};

const useRegisterGuildDialogCharactersSide = (dialogState: "create" | "update") => {
  const guildDetailsModel = useContext(GuildDetailsModelContext)!;
  const { roster } = useSelector((state: RootState) => state.rosterState);

  const { isLoading: isRosterLoading } = useFetchRoster();
  const { isLoading: isRegistrationsLoading, data } = useFetchCharacterGuildRegistrations(({
    "create": undefined,
    "update": guildDetailsModel.id
  })[dialogState]);

  const [registrations, setRegistrations] = useState<string[]>([]);

  useEffect(
    () => setRegistrations(Object.entries(data ?? {}).map(([key]) => (key))),
    [data]
  );

  const getRegistrationState = useCallback((characterId: string) => {
    if (dialogState === "create")
      return "hidden";

    return registrations.includes(characterId)
      ? "registered"
      : "unregistered";
  }, [dialogState, registrations]);

  const registrationsHandler = (handlerState: "add" | "remove", id: string) =>
    setRegistrations((prev) => ({
      "add": () => [...prev, id],
      "remove": () => prev.filter((cid => cid !== id))
    })[handlerState]());

  return {
    isLoading: (isRosterLoading || isRegistrationsLoading),
    roster,
    getRegistrationState,
    registrationsHandler
  };
};

export default CharactersSide;
