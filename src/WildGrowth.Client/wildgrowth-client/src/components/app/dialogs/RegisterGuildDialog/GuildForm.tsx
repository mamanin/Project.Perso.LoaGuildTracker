import FormTextField from "@/components/shared/form/FormTextField.tsx";
import useCreateOrRegisterToGuild from "@/core/hooks/app/guild/createOrRegisterToGuildHook.ts";
import useFieldTrigger from "@/core/hooks/common/fieldTriggerHook.ts";
import CreateOrRegisterToGuildFormModel, { createOrRegisterToGuildFormModelSchema, initialCreateOrRegisterToGuildFormModel } from "@/core/models/guild/CreateOrRegisterToGuildFormModel.ts";
import { yupResolver } from "@hookform/resolvers/yup";
import { Box, Button, Typography } from "@mui/material";
import { Form, FormSubmitHandler, useForm, useWatch } from "react-hook-form";

const GuildForm = () => {
  const { state, control, formState, onSubmit, isPending } = useRegisterGuildDialogGuildForm();

  return (
    <Form
      control={control}
      onSubmit={onSubmit}>
      <Box
        className="flex flex-col gap-4">
        <Box className={"flex flex-col gap-3"}>
          <Typography
            variant="h2">
            Create a guild
          </Typography>

          <FormTextField<CreateOrRegisterToGuildFormModel>
            name="name"
            control={control}
            placeholder={"Name of the guild..."}
            disabled={state === "register"}
            fullwidth/>

          <Typography
            variant="h2">
            Join a guild
          </Typography>

          <FormTextField<CreateOrRegisterToGuildFormModel>
            name="sharedCode"
            control={control}
            placeholder={"Shared code..."}
            disabled={state === "create"}
            fullwidth/>
        </Box>

        <Box className={"flex-1"}/>

        {
          state !== "init" && (
            <Button
              type="submit"
              variant="outlined"
              className="self-end w-[100px] align-bottom"
              disabled={!formState.isValid || isPending}>
              {
                ({
                  "create": "Create",
                  "register": "Register",
                  "init": undefined
                })[state]
              }
            </Button>
          )
        }
      </Box>
    </Form>
  );
};

const useRegisterGuildDialogGuildForm = () => {
  const { isPending, createOrRegister } = useCreateOrRegisterToGuild();

  const { control, formState, setValue } = useForm<CreateOrRegisterToGuildFormModel>({
    defaultValues: initialCreateOrRegisterToGuildFormModel,
    resolver: yupResolver(createOrRegisterToGuildFormModelSchema)
  });

  const state = useWatch({
    name: "state",
    control
  });

  useFieldTrigger(
    "name",
    control,
    (data) => setValue("state", data !== "" ? "create" : "init")
  );

  useFieldTrigger(
    "sharedCode",
    control,
    (data) => setValue("state", data !== "" ? "register" : "init")
  );

  const onSubmit: FormSubmitHandler<CreateOrRegisterToGuildFormModel> = (values) =>
    formState.isValid ? createOrRegister(values.data) : undefined;

  return {
    state,
    control,
    formState,
    onSubmit,
    isPending
  };
};

export default GuildForm;
