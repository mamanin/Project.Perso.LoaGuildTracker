import { yupResolver } from '@hookform/resolvers/yup';
import { Box, Button, Typography } from '@mui/material';
import { Form, type FormSubmitHandler, useForm, useWatch } from 'react-hook-form';
import FormTextField from '@/components/shared/form/FormTextField.tsx';
import useCreateOrRegisterToGuild from '@/core/hooks/app/guild/createOrRegisterToGuildHook.ts';
import useFieldTrigger from '@/core/hooks/common/fieldTriggerHook.ts';
import type CreateOrRegisterToGuildFormModel from '@/core/models/guild/CreateOrRegisterToGuildFormModel.ts';
import {
  createOrRegisterToGuildFormModelSchema,
  initialCreateOrRegisterToGuildFormModel,
} from '@/core/models/guild/CreateOrRegisterToGuildFormModel.ts';

const GuildForm = () => {
  const { state, control, formState, onSubmit, isPending } = useRegisterGuildDialogGuildForm();

  return (
    <Form control={control} onSubmit={onSubmit}>
      <Box className='flex flex-col gap-4'>
        <Box className={'flex flex-col gap-3'}>
          <Typography variant='h2'>Create a guild</Typography>

          <FormTextField<CreateOrRegisterToGuildFormModel>
            control={control}
            disabled={state === 'register'}
            fullwidth
            name='name'
            placeholder={'Name of the guild...'}
          />

          <Typography variant='h2'>Join a guild</Typography>

          <FormTextField<CreateOrRegisterToGuildFormModel>
            control={control}
            disabled={state === 'create'}
            fullwidth
            name='sharedCode'
            placeholder={'Shared code...'}
          />
        </Box>

        <Box className={'flex-1'} />

        {state !== 'init' && (
          <Button
            className='w-[100px] self-end align-bottom'
            disabled={!formState.isValid || isPending}
            type='submit'
            variant='outlined'>
            {{ create: 'Create', init: undefined, register: 'Register' }[state]}
          </Button>
        )}
      </Box>
    </Form>
  );
};

const useRegisterGuildDialogGuildForm = () => {
  const { isPending, createOrRegister } = useCreateOrRegisterToGuild();

  const { control, formState, setValue } = useForm<CreateOrRegisterToGuildFormModel>({
    defaultValues: initialCreateOrRegisterToGuildFormModel,
    resolver: yupResolver(createOrRegisterToGuildFormModelSchema),
  });

  const state = useWatch({ control, name: 'state' });

  useFieldTrigger('name', control, data => setValue('state', data === '' ? 'init' : 'create'));

  useFieldTrigger('sharedCode', control, data =>
    setValue('state', data === '' ? 'init' : 'register'),
  );

  const onSubmit: FormSubmitHandler<CreateOrRegisterToGuildFormModel> = values =>
    formState.isValid ? createOrRegister(values.data) : undefined;

  return { control, formState, isPending, onSubmit, state };
};

export default GuildForm;
