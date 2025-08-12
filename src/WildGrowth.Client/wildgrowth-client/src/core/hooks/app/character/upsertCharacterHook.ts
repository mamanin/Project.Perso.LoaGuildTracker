import CharacterFormModel from "@/core/models/roster/CharacterFormModel.ts";
import { characterService } from "@/core/services/characterService";
import useRosterHandler from "@/core/stores/handlers/rosterHandler";
import { snackbarSuccess } from "@/core/utils/snackbarUtil.ts";
import { useMutation } from "@tanstack/react-query";
import { UseFormReset } from "react-hook-form";

const useUpsertCharacter = (cardState: "create" | "update", reset: UseFormReset<CharacterFormModel>) => {
  const { addCharacter, updateCharacter } = useRosterHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (character: CharacterFormModel) => ({
      "create": () => characterService.createCharacter(character),
      "update": () => characterService.updateCharacter({
        id: character.id!,
        character: character
      })
    })[cardState](),
    onSuccess: (result) => ({
      "create": () => {
        reset();
        addCharacter(result);
        snackbarSuccess(`${result.name} created successfully.`);
      },
      "update": () => {
        updateCharacter(result);
        snackbarSuccess(`${result.name} updated successfully.`);
      }
    })[cardState](),
    onError: (_, character) => {
      snackbarSuccess(({
        "create": `Unable to create character ${character.name}.`,
        "update": `Unable to update character ${character.name}.`
      })[cardState]);
    }
  });

  return {
    isPending,
    upsert: mutate
  };
};

export default useUpsertCharacter;
