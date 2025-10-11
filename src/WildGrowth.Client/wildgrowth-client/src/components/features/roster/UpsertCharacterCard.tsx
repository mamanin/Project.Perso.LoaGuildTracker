import { yupResolver } from '@hookform/resolvers/yup';
import { Box } from '@mui/material';
import { type FormSubmitHandler, useForm, useWatch } from 'react-hook-form';
import { useSelector } from 'react-redux';
import CustomSvgIcon from '@/components/shared/CustomSvgIcon.tsx';
import EditableSelect from '@/components/shared/form/EditableSelect.tsx';
import EditableTypography from '@/components/shared/form/EditableTypography.tsx';
import FormCard from '@/components/shared/form/FormCard.tsx';
import useCreateCharacter from '@/core/hooks/app/character/createCharacterHook';
import useUpdateCharacter from '@/core/hooks/app/character/updateCharacterHook';
import type CharacterDisplayModel from '@/core/models/roster/CharacterDisplayModel.ts';
import type CharacterFormModel from '@/core/models/roster/CharacterFormModel';
import {
  characterFormModelSchema,
  createCharacterOptions,
  initialCharacterFormModel,
  updateCharacterOptions,
} from '@/core/models/roster/CharacterFormModel';
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import type { RootState } from '@/core/stores/store.ts';

type UpsertCharacterCardProps = {
  cardState: 'create' | 'update';
  characterDetails?: CharacterDisplayModel;
};

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const {
    classes,
    formOptions,
    control,
    formState,
    reset,
    onSubmit,
    classDisplay: [icon, image],
  } = useUpsertCharacterCard(props.cardState, props.characterDetails);

  return (
    <FormCard<CharacterFormModel>
      background={image}
      cancelChanges={reset}
      cardState={props.cardState}
      control={control}
      formState={formState}
      saveChanges={onSubmit}>
      {(isEditing: boolean) =>
        control && (
          <Box className={'flex h-full flex-col justify-end'}>
            {icon && (
              <Box className={'flex-1 pl-1.5'} sx={{ paddingTop: !isEditing ? '0.375rem' : 0 }}>
                <CustomSvgIcon url={icon} />
              </Box>
            )}

            <EditableSelect<CharacterFormModel, string>
              control={control}
              isEditing={formOptions.isClassEditable && isEditing}
              name={'classType'}
              options={configStateSelector.getClassesOptions({ classes })}
              placeholder='Class'
              variant='h4'
            />

            <EditableTypography<CharacterFormModel>
              control={control}
              hiddenError
              isDefaultFocus={props.cardState === 'create'}
              isEditing={formOptions.isNameEditable && isEditing}
              name={'name'}
              placeholder='Name'
              variant='h1'
            />

            <Box className={'w-3/5'}>
              <EditableTypography<CharacterFormModel>
                control={control}
                hiddenError
                isDefaultFocus={props.cardState === 'update'}
                isEditing={formOptions.isiLvlEditable && isEditing}
                name={'iLvl'}
                placeholder='iLvl'
                type='number'
                variant='h5'
              />
            </Box>
          </Box>
        )
      }
    </FormCard>
  );
};

const useUpsertCharacterCard = (
  cardState: 'create' | 'update',
  currentCharacter?: CharacterDisplayModel,
) => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const { control, formState, reset } = useForm<CharacterFormModel>({
    defaultValues: currentCharacter ?? initialCharacterFormModel,
    resolver: yupResolver(characterFormModelSchema),
  });

  const { create } = useCreateCharacter(reset);
  const { update } = useUpdateCharacter();

  const formOptions = { create: createCharacterOptions, update: updateCharacterOptions }[cardState];

  const classDisplay = useWatch({
    compute: (type: string) => [
      configStateSelector.getClassIcon({ classes, classType: type }),
      configStateSelector.getClassImage({ classes, classType: type }),
    ],
    control: control,
    name: 'classType',
  });

  const onSubmit: FormSubmitHandler<CharacterFormModel> = values =>
    formState.isValid ? { create: create, update: update }[cardState](values.data) : undefined;

  return { classDisplay, classes, control, formOptions, formState, onSubmit, reset };
};

export default UpsertCharacterCard;
