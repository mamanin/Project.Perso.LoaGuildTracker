import { Box, Button, Typography } from "@mui/material";
import TextInputField from "../../../shared/TextInputField.tsx";
import { nameof } from "ts-simple-nameof";
import CreateGuildFormModel, { initialCreateGuildFormModel } from "../../../../core/models/guild/CreateGuildFormModel.ts";
import RegisterToGuildFormModel, { initialRegisterToGuildFormModel } from "../../../../core/models/guild/RegisterToGuildFormModel.ts";
import EntityShips from "../../../shared/EntityShips.tsx";
import Loader from "../../../shared/Loader.tsx";
import useCreateGuildFormModel from "../../../../core/hooks/guild/createGuildFormHook.ts";
import useRegisterToGuildFormModel from "../../../../core/hooks/guild/registerToGuildFormHook.ts";
import useCreateGuild from "../../../../core/hooks/guild/createGuildHook.ts";
import useRegisterToGuild from "../../../../core/hooks/guild/registerToGuildHook.ts";
import { useMemo } from "react";

const RegisterGuildDialogGuildForm = () => {
  const { 
    isLoading, isCreateForm, isRegisterForm, createGuildState, registerToGuildState,
    handleCreateGuildChange, handleRegisterToGuildChange, action, validate
  } = useRegisterGuildDialogGuildForm();
  
  return (
    <>
      {
        isCreateForm && (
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
        isRegisterForm && (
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
          <EntityShips
            label={createGuildState.name}
            variant={'h2'}
            toolTip="NEW GUILD !"/>
        )
      }

      <Box className={"flex-1"} />


      {
        (isCreateForm || isRegisterForm) && (
          <Button
            variant="outlined"
            className="self-end w-[100px] align-bottom"
            disabled={!validate.isValid}
            onClick={() => action}>
            {
              isLoading
                ? (
                  <Loader
                    size={18}
                    isFitLoader/>
                )
                : isCreateForm ? "Create" : "Join"
            }
          </Button>
        )
      }
    </>
  );
}

const useRegisterGuildDialogGuildForm = () => {
  const { createGuildState, handleChange: handleCreateGuildChange  } = useCreateGuildFormModel();
  const { registerToGuildState, handleChange: handleRegisterToGuildChange } = useRegisterToGuildFormModel();
  
  const { isLoading: isCreateGuildLoading, createGuild, validate: validateCreateGuild } = useCreateGuild();
  const { isLoading: isRegisterToGuildLoading, registerToGuild, validate: validateRegisterToGuild } = useRegisterToGuild();
  
  const isCreateForm = useMemo(
    () => createGuildState !== initialCreateGuildFormModel,
    [createGuildState]
  );
  
  const isRegisterForm = useMemo(
    () => registerToGuildState !== initialRegisterToGuildFormModel,
    [registerToGuildState]
  );
  
  const action = useMemo(
    () => {
      if (isCreateForm) return createGuild(createGuildState);
      if (isRegisterForm) return registerToGuild(registerToGuildState);
      return undefined;
    }, 
    [isCreateForm, isRegisterForm, createGuild, registerToGuild, createGuildState, registerToGuildState]
  );
  
  const validate = useMemo(
    () => {
      if (isCreateForm) return validateCreateGuild(createGuildState);
      if (isRegisterForm) return validateRegisterToGuild(registerToGuildState);
      return { isValid: false, errors: [] };
    },
    [isCreateForm, isRegisterForm, validateCreateGuild, validateRegisterToGuild, createGuildState, registerToGuildState]
  );
  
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
  }
}

export default RegisterGuildDialogGuildForm;
