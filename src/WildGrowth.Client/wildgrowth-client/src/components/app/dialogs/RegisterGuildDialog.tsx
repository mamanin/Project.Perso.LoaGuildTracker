import { ForwardedRef, forwardRef, useEffect, useImperativeHandle, useState } from 'react';
import { Box, Button, Typography } from '@mui/material';
import BaseDialog from "../../shared/BaseDialog.tsx";
import sizeConfig from "../../../core/configs/sizeConfig.ts";
import GuildOptionsModel from "../../../core/models/guild/GuildOptionsModel.ts";
import { guildService } from "../../../core/services/guildService.ts";
import TextInputField from "../../shared/TextInputField.tsx";
import RegisterToGuildModel, { initialRegisterToGuildModel } from "../../../core/models/guild/RegisterToGuildModel.ts";
import CreateGuildModel, { initialCreateGuildModel } from "../../../core/models/guild/CreateGuildModel.ts";
import { nameof } from "ts-simple-nameof";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { characterService } from "../../../core/services/characterService.ts";
import useRosterHandler from "../../../core/stores/handlers/rosterHandler.ts";
import EntityShips from "../../shared/EntityShips.tsx";
import GuildDetailsModel from "../../../core/models/guild/GuildDetailsModel.ts";
import CustomSvgIcon from "../../shared/CustomSvgIcon.tsx";
import AddIcon from '@mui/icons-material/Add';
import RemoveIcon from '@mui/icons-material/Remove';
import colorConfig from "../../../core/configs/colorConfig.ts";
import Loader from "../../shared/Loader.tsx";
import useGuildHandler from "../../../core/stores/handlers/guildHandler.ts";

export type RegisterGuildDialogRef = {
  openDialog: () => void;
}

type RegisterGuildDialogProps = {
  isNew?: boolean;
  selectedGuild?: GuildOptionsModel;
  setSelectedGuild: (guild: GuildOptionsModel) => void;
}

const RegisterGuildDialog = forwardRef((props: RegisterGuildDialogProps, ref: ForwardedRef<RegisterGuildDialogRef | undefined>) => {
  const { rosterCharacters } = useSelector((state: RootState) => state.rosterState);
  const [isOpen, setIsOpen] = useState<boolean>(false);
  const [isActionLoading, setIsActionLoading] = useState<boolean>(false);
  const [isCharacterLoading, setIsCharacterLoading] = useState<string[]>([]);
  const [createGuildForm, setCreateGuildForm] = useState<CreateGuildModel>(initialCreateGuildModel);
  const [registerToGuildForm, setRegisterToGuildForm] = useState<RegisterToGuildModel>(initialRegisterToGuildModel);
  const [selectedGuildDetails, setSelectedGuildDetails] = useState<GuildDetailsModel | undefined>(undefined);
  const [charactersInGuild, setCharactersInGuild] = useState<string[] | undefined>(undefined);
  const { setCharacters } = useRosterHandler();
  const { registerGuild } = useGuildHandler();

  const isCreating = props.isNew && (createGuildForm.name !== "");
  const isRegistering = props.isNew && (registerToGuildForm.sharedCode !== "");

  useImperativeHandle(ref, (): RegisterGuildDialogRef => ({
    openDialog
  }));

  useEffect(() => {
    if (rosterCharacters.length > 0)
      return;

    characterService
      .getRosterCharacters()
      .then(setCharacters);
  }, []);

  useEffect(() => {
    setSelectedGuildDetails(props.selectedGuild ? {
      id: props.selectedGuild.value,
      name: props.selectedGuild.label
    } : undefined)

    return () => setSelectedGuildDetails(undefined);
  }, [props.selectedGuild]);

  useEffect(() => {
    if (!!props.isNew
      || !isOpen
      || props.selectedGuild?.value === undefined)
      return;

    guildService
      .getGuildUserCharacters(props.selectedGuild.value)
      .then(characterRelations =>
        setCharactersInGuild(Object
          .entries(characterRelations)
          .map(([key,]) => (key))))
      .finally(() => setIsCharacterLoading([]));

    return () => {
      setIsCharacterLoading(rosterCharacters.map(x => x.id!));
      setCharactersInGuild(undefined);
    };
  }, [props.isNew, isOpen, props.selectedGuild?.value]);

  const handleCreateGuildChange = (name: string, value: any) =>
    setCreateGuildForm((prevState) => ({
      ...prevState,
      [name]: value
    }));

  const handleRegisterToGuildChange = (name: string, value: any) =>
    setRegisterToGuildForm((prevState) => ({
      ...prevState,
      [name]: value
    }));

  const openDialog = () =>
    setIsOpen(true);

  const createGuild = () => {
    setIsActionLoading(true);

    guildService
      .createGuild(createGuildForm)
      .then(guild => registerGuild({
        label: guild.name,
        value: guild.id
      }))
      .finally(() => setIsActionLoading(false));
  }

  const registerToGuild = () => {
    setIsActionLoading(true);

    guildService
      .registerToGuild(registerToGuildForm)
      .then(guild => registerGuild({
        label: guild.name,
        value: guild.id
      }))
      .finally(() => setIsActionLoading(false));
  }

  const handleAddCharacter = (characterId: string) => {
    if (!selectedGuildDetails)
      return;

    setIsCharacterLoading(items => [...items, characterId]);

    guildService
      .registerCharacterToGuild(selectedGuildDetails.id, { characterId: characterId })
      .then(() =>
        setCharactersInGuild(items => items ? [...items, characterId] : [characterId]))
      .finally(() =>
        setIsCharacterLoading(items => items.filter(x => x !== characterId)));
  }

  const handleRemoveCharacter = (characterId: string) => {
    if (!selectedGuildDetails)
      return;

    setIsCharacterLoading(items => [...items, characterId]);

    guildService
      .removeCharacterFromGuild(selectedGuildDetails.id, characterId)
      .then(() =>
        setCharactersInGuild(items => (items ?? []).filter(x => x !== characterId)))
      .finally(() =>
        setIsCharacterLoading(items => items.filter(x => x !== characterId)));
  }

  return (
    <BaseDialog
      state={isOpen}
      stateAction={setIsOpen}
      width={sizeConfig.dialogs.guild.width}
      hideTitle
      hideActions>
      <Box className={"flex flex-wrap gap-x-8 gap-y-4"}>
        <Box
          className={"hidden-auto-scroll flex-1 flex flex-col gap-4"}
          sx={{
            minWidth: sizeConfig.dialogs.guild.panel.width
          }}>
          {
            props.isNew && (
              <>
                {
                  !isRegistering && (
                    <Box className={"flex flex-col gap-3"}>
                      <Typography
                        variant="h2">
                        Create a guild
                      </Typography>

                      <TextInputField
                        value={createGuildForm.name}
                        setValueAction={v =>
                          handleCreateGuildChange(nameof<CreateGuildModel>(x => x.name), v)}
                        placeholder={"Name of the guild..."}
                        fullwidth/>
                    </Box>
                  )
                }

                {
                  !isCreating && (
                    <Box className={"flex flex-col gap-3"}>
                      <Typography
                        variant="h2">
                        Join a guild
                      </Typography>

                      <TextInputField
                        value={registerToGuildForm.sharedCode}
                        setValueAction={v =>
                          handleRegisterToGuildChange(nameof<RegisterToGuildModel>(x => x.sharedCode), v)}
                        placeholder={"Shared code..."}
                        fullwidth/>
                    </Box>
                  )
                }
              </>
            )
          }

          {
            isCreating && (
              <EntityShips
                label={createGuildForm.name}
                variant={'h2'}
                toolTip="NEW GUILD !"/>
            )
          }

          {
            (!props.isNew || isRegistering) && selectedGuildDetails && (
              <EntityShips
                label={selectedGuildDetails.name}
                variant={'h2'}/>
            )
          }

          <Box className={"flex-1"} />

          {
            props.isNew && (isCreating || isRegistering) && (
              <Button
                variant="outlined"
                className="self-end w-[100px] align-bottom"
                disabled={!isCreating && !isRegistering}
                onClick={isCreating ? createGuild : registerToGuild}>
                {
                  isActionLoading
                    ? (
                      <Loader
                        size={18}
                        isFitLoader/>
                    )
                    : isCreating ? "Create" : "Join"
                }
              </Button>
            )
          }

          {
            !props.isNew && (
              <Button
                variant="outlined"
                className="self-end w-[100px] align-bottom"
                onClick={undefined}
                sx={{
                  borderColor: `${colorConfig.colors.red} !important`,
                }}>
                {
                  isActionLoading
                    ? (
                      <Loader
                        size={18}
                        isFitLoader/>
                    )
                    : "Leave"
                }
              </Button>
            )
          }
        </Box>

        <Box
          className={"flex-1 flex flex-col h-fit gap-2"}
          sx={{
            minWidth: sizeConfig.dialogs.guild.panel.width
          }}>
          {
            rosterCharacters && rosterCharacters.map((character) => character.id && (
              <EntityShips
                key={character.id}
                label={character.name}
                variant={'h4'}
                prepends={(
                  <CustomSvgIcon
                    url={character.icon}/>
                )}
                actions={
                  !props.isNew ? (
                    isCharacterLoading.includes(character.id) ? (
                      <Loader
                        size={18}
                        isFitLoader/>
                    ) : (
                      charactersInGuild !== undefined
                      ? charactersInGuild.includes(character.id) ? (
                        <RemoveIcon
                          className={"clickable"}
                          sx={{ fill: `${colorConfig.colors.red} !important` }}
                          onClick={() => handleRemoveCharacter(character.id!)}/>
                      ) : (
                        <AddIcon
                          className={"clickable"}
                          sx={{ fill: `${colorConfig.colors.green} !important` }}
                          onClick={() => handleAddCharacter(character.id!)}/>
                      ) : undefined
                    )
                  ) : undefined}/>
            ))
          }
        </Box>
      </Box>
    </BaseDialog>
  );
});

export default RegisterGuildDialog;
