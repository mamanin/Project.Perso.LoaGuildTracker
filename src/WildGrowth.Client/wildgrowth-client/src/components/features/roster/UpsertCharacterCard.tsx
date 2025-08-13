import CustomSvgIcon from "@/components/shared/CustomSvgIcon.tsx";
import EditableSelect from "@/components/shared/form/EditableSelect.tsx";
import EditableTypography from "@/components/shared/form/EditableTypography.tsx";
import FormCard from "@/components/shared/form/FormCard.tsx";
import useCreateCharacter from "@/core/hooks/app/character/createCharacterHook";
import useUpdateCharacter from "@/core/hooks/app/character/updateCharacterHook";
import CharacterDisplayModel from '@/core/models/roster/CharacterDisplayModel.ts';
import CharacterFormModel, { characterFormModelSchema, createCharacterOptions, initialCharacterFormModel, updateCharacterOptions } from "@/core/models/roster/CharacterFormModel";
import { configStateSelector } from '@/core/stores/selectors/configStateSelector.ts';
import { RootState } from "@/core/stores/store.ts";
import { yupResolver } from "@hookform/resolvers/yup";
import { Box } from '@mui/material';
import { FormSubmitHandler, useForm, useWatch } from 'react-hook-form';
import { useSelector } from "react-redux";

type UpsertCharacterCardProps = {
  cardState: "create" | "update";
  characterDetails?: CharacterDisplayModel;
}

const UpsertCharacterCard = (props: UpsertCharacterCardProps) => {
  const {
    classes, formOptions, control, formState, reset, onSubmit, classDisplay: [icon, image]
  } = useUpsertCharacterCard(props.cardState, props.characterDetails);

  return (
    <FormCard<CharacterFormModel>
      cardState={props.cardState}
      control={control}
      formState={formState}
      saveChanges={onSubmit}
      cancelChanges={reset}
      background={image}>
      {(isEditing: boolean) => control && (
        <Box className={'flex flex-col justify-end h-full'}>
          {
            icon && (
              <Box
                sx={{
                  paddingTop: !isEditing ? '0.375rem' : 0
                }}
                className={'flex-1 pl-1.5'}>
                <CustomSvgIcon
                  url={icon}/>
              </Box>
            )
          }

          <EditableSelect<CharacterFormModel, string>
            isEditing={formOptions.isClassEditable && isEditing}
            name={"classType"}
            control={control}
            options={configStateSelector.getClassesOptions({ classes })}
            placeholder="Class"
            variant="h4"
          />

          <EditableTypography<CharacterFormModel>
            isEditing={formOptions.isNameEditable && isEditing}
            name={"name"}
            control={control}
            placeholder="Name"
            isDefaultFocus={props.cardState === "create"}
            hiddenError
            variant="h1"
          />

          <Box className={'w-3/5'}>
            <EditableTypography<CharacterFormModel>
              isEditing={formOptions.isiLvlEditable && isEditing}
              name={"iLvl"}
              control={control}
              type="number"
              placeholder="iLvl"
              isDefaultFocus={props.cardState === "update"}
              hiddenError
              variant="h5"
            />
          </Box>
        </Box>
      )}
    </FormCard>
  );
};

const useUpsertCharacterCard = (cardState: "create" | "update", currentCharacter?: CharacterDisplayModel) => {
  const { classes } = useSelector((state: RootState) => state.configState);

  const { control, formState, reset } = useForm<CharacterFormModel>({
    defaultValues: currentCharacter ?? initialCharacterFormModel,
    resolver: yupResolver(characterFormModelSchema)
  });

  const { create } = useCreateCharacter(reset);
  const { update } = useUpdateCharacter();

  const formOptions = ({
    "create": createCharacterOptions,
    "update": updateCharacterOptions
  })[cardState];

  const classDisplay = useWatch({
    name: "classType",
    control: control,
    compute: (type: string) =>
      [
        configStateSelector.getClassIcon({ classes, classType: type }),
        configStateSelector.getClassImage({ classes, classType: type })
      ]
  });

  const onSubmit: FormSubmitHandler<CharacterFormModel> = (values) =>
    formState.isValid
      ? ({
        "create": create,
        "update": update
      })[cardState](values.data)
      : undefined;

  return {
    classes,
    formOptions,
    control,
    formState,
    reset,
    onSubmit,
    classDisplay
  };
};

export default UpsertCharacterCard;

