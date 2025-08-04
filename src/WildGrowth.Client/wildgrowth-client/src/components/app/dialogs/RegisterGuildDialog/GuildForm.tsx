import EntityChip from "@/components/shared/EntityChip.tsx";
import Loader from "@/components/shared/Loader.tsx";
import TextInputField from "@/components/shared/TextInputField.tsx";
import useCreateGuildFormModel from "@/core/hooks/app/guild/createGuildFormHook.ts";
import useCreateGuild from "@/core/hooks/app/guild/createGuildHook.ts";
import useRegisterToGuildFormModel from "@/core/hooks/app/guild/registerToGuildFormHook.ts";
import useRegisterToGuild from "@/core/hooks/app/guild/registerToGuildHook.ts";
import CreateGuildFormModel from "@/core/models/guild/CreateGuildFormModel.ts";
import RegisterToGuildFormModel from "@/core/models/guild/RegisterToGuildFormModel.ts";
import { Box, Button, Typography } from "@mui/material";
import { nameof } from "ts-simple-nameof";

const GuildForm = () => {
  const {
    isLoading, isCreateForm, isRegisterForm, createGuildState, registerToGuildState,
    handleCreateGuildChange, handleRegisterToGuildChange, action, validate
  } = useRegisterGuildDialogGuildForm();

  return (
    <>
      {
        !isRegisterForm && (
          <Box className={"flex flex-col gap-3"}>
            <Typography
              variant="h2">
              Create a guild
            </Typography>

            <TextInputField
              value={createGuildState.name}
              setValueAction={v =>
                handleCreateGuildChange(nameof<CreateGuildFormModel>(x => x.name), v)}
              placeholder={"Name of the guild..."}
              fullwidth/>
          </Box>
        )
      }

      {
        !isCreateForm && (
          <Box className={"flex flex-col gap-3"}>
            <Typography
              variant="h2">
              Join a guild
            </Typography>

            <TextInputField
              value={registerToGuildState.sharedCode}
              setValueAction={v =>
                handleRegisterToGuildChange(nameof<RegisterToGuildFormModel>(x => x.sharedCode), v)}
              placeholder={"Shared code..."}
              fullwidth/>
          </Box>
        )
      }

      {
        isCreateForm && (
          <EntityChip
            label={createGuildState.name}
            variant={'h2'}
            toolTip="NEW GUILD !"/>
        )
      }

      <Box className={"flex-1"}/>


      {
        (isCreateForm || isRegisterForm) && (
          <Button
            variant="outlined"
            className="self-end w-[100px] align-bottom"
            disabled={!validate.isValid}
            onClick={() => action()}>
            {
              isLoading
                ? (
                  <Loader
                    size={18}
                    width="full"/>
                )
                : isCreateForm ? "Create" : "Join"
            }
          </Button>
        )
      }
    </>
  );
};

// TODO: refacto
const useRegisterGuildDialogGuildForm = () => {
  const { createGuildState, handleChange: handleCreateGuildChange } = useCreateGuildFormModel();
  const { registerToGuildState, handleChange: handleRegisterToGuildChange } = useRegisterToGuildFormModel();

  const { isPending: isCreateGuildLoading, createGuild, validate: validateCreateGuild } = useCreateGuild();
  const {
    isPending: isRegisterToGuildLoading, registerToGuild, validate: validateRegisterToGuild
  } = useRegisterToGuild();

  const isCreateForm = createGuildState.name !== "";
  const isRegisterForm = registerToGuildState.sharedCode !== "";

  const validate =
    isCreateForm ? validateCreateGuild(createGuildState) :
      isRegisterForm ? validateRegisterToGuild(registerToGuildState) :
        { isValid: false, errors: [] };

  const action = () => {
    if (!validate.isValid) return undefined;
    if (isCreateForm) return createGuild(createGuildState);
    if (isRegisterForm) return registerToGuild(registerToGuildState);
    return undefined;
  };

  return {
    isLoading: isCreateGuildLoading || isRegisterToGuildLoading,

    isCreateForm,
    isRegisterForm,

    createGuildState,
    registerToGuildState,

    handleCreateGuildChange,
    handleRegisterToGuildChange,

    action,
    validate
  };
};

export default GuildForm;
