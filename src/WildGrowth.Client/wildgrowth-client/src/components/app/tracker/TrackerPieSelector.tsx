import { Dispatch, ReactElement, RefObject, SetStateAction, useCallback, useEffect, useState } from "react";
import ProgressOptionModel from "../../../core/models/tracker/ProgressOptionModel.ts";
import TrackerItemModel from "../../../core/models/tracker/TrackerItemModel.ts";
import TrackerPieSelectorStepsEnum from "../../../core/models/tracker/TrackerPieSelectorStepsEnum.ts";
import PieOptionModel from "../../../core/models/tracker/PieOptonModel.ts";
import { Box, Typography } from "@mui/material";
import zIndexConfig from "../../../core/configs/zIndexConfig.ts";
import colorConfig from "../../../core/configs/colorConfig.ts";
import ClickHandler from "../../shared/ClickHandler.tsx";
import { setSelectorState } from "../../../core/stores/features/trackerStateSlice.ts";
import RaidModel from "../../../core/models/config/RaidModel.ts";
import { useDispatch } from "react-redux";
import useCenteredPosition from "../../../core/hooks/shared/centeredPositionHook.ts";
import CharacterTrackerOptionsModel from "../../../core/models/tracker/CharacterTrackerOptionsModel.ts";

type TrackerPieSelectorProps = {
  selectorRef: RefObject<HTMLDivElement | null>;
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
  trackerItemSetup: TrackerItemModel;
  setTrackerItemSetup: Dispatch<SetStateAction<TrackerItemModel>>;
  selectorOptions: ProgressOptionModel[];

  children: (isEditing: boolean, enableEditingHandler?: () => void) => ReactElement;
}

type TrackerPieSelectorOptimizerProps = TrackerPieSelectorProps & {
  options: CharacterTrackerOptionsModel;
}

const TrackerPieSelectorOptimizer = (props: TrackerPieSelectorOptimizerProps) =>
  !props.options.isEditable
    ? props.children(false)
    : <TrackerPieSelector {...props}/>;

const TrackerPieSelector = (props: TrackerPieSelectorProps) => {
  const { isEditing, pieOption, pieStep, handleTrackerChange, enableEditingHandler, resetSelector }
    = useTrackerPieSelector(props.raidDetails, props.trackerItem, props.saveChanges, props.trackerItemSetup, props.setTrackerItemSetup, props.selectorOptions);
  const { centerPoint } = useCenteredPosition(isEditing, props.selectorRef);

  return (
    <>
      {
        props.children(isEditing, enableEditingHandler)
      }

      {
        isEditing && centerPoint && pieOption.map((item, index) => (
          <Box
            key={index}
            className={'fixed pointer-events-none w-[180px] h-[180px]'}
            sx={{
              ...centerPoint,
              zIndex: zIndexConfig.pieSelector.zIndex,
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
              transform: `translate(-50%, -50%) rotate(${(index) * (360 / pieOption.length)}deg)`
            }}>
            <Box
              onClick={() => handleTrackerChange(pieStep, item.value)}
              className="absolute pointer-events-auto w-[100%] h-[100%]"
              sx={{
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${(360 / pieOption.length)}deg)`,
                backgroundColor: colorConfig.app.backgroundColorLighter,
                '&:hover': {
                  backgroundColor: colorConfig.app.backgroundColorLight
                }
              }}>
            </Box>
            <Box
              className="absolute w-[80%] h-[80%] top-[10%] left-[10%] text-center"
              sx={{
                transform: `rotate(${(360 / pieOption.length) - ((360 / pieOption.length) / 2)}deg)`
              }}>
              <Typography
                variant="subtitle2"
                sx={{
                  color: item.labelColor ?? colorConfig.colors.white,
                  transform: `rotate(-${(360 / pieOption.length) - ((360 / pieOption.length) / 2) + (index * (360 / pieOption.length))}deg)`
                }}>
                {item.label}
              </Typography>
            </Box>
          </Box>
        ))
      }

      {
        isEditing && (
          <ClickHandler
            zIndex={zIndexConfig.pieSelector.outsideClickHandler.zIndex}
            handleClick={() => {
              props.setTrackerItemSetup({ ...props.trackerItem });
              resetSelector();
            }}/>
        )
      }
    </>
  );
};

const useTrackerPieSelector = (
  raidDetails: RaidModel,
  trackerItem: TrackerItemModel,
  saveChanges: (value: TrackerItemModel) => void,
  trackerItemSetup: TrackerItemModel,
  setTrackerItemSetup: Dispatch<SetStateAction<TrackerItemModel>>,
  selectorOptions: ProgressOptionModel[]
) => {
  const dispatch = useDispatch();
  const [isEditing, setIsEditing] = useState<boolean>(false);
  const [pieStep, setPieStep] = useState<TrackerPieSelectorStepsEnum>(TrackerPieSelectorStepsEnum.PROGRESS);
  const [pieOption, setPieOption] = useState<PieOptionModel[]>(selectorOptions);

  const handleTrackerChange = useCallback(
    (currentStep: TrackerPieSelectorStepsEnum, value: string | number) => {
      setPieStep((prevState) =>
        currentStep === selectorOptions.find((item) =>
          item.value === (
            currentStep === TrackerPieSelectorStepsEnum.PROGRESS
              ? value
              : trackerItemSetup.progress))?.lastStep
          ? TrackerPieSelectorStepsEnum.SAVE
          : prevState + 1
      );

      setTrackerItemSetup((prevState) => ({
        ...prevState,
        [TrackerPieSelectorStepsEnum[pieStep].toLowerCase()]: value
      }));
    },
    [pieStep, selectorOptions, setTrackerItemSetup, trackerItemSetup.progress]
  );

  const setPieOptionHandler = useCallback(
    (options: PieOptionModel[]) => {
      if (options.length === 1) {
        handleTrackerChange(pieStep, options[0].value);
        return;
      }

      setPieOption(options);
    },
    [handleTrackerChange, pieStep]
  );

  const goToModes = useCallback(
    () => setPieOptionHandler(
      Object
        .keys(raidDetails.gates)
        .map((mode) => ({
          label: mode,
          value: mode
        }))),
    [raidDetails.gates, setPieOptionHandler]
  );

  const goToGates = useCallback(
    (value: string) => setPieOptionHandler(
      raidDetails.gates[value]
        .map((item) => ({
          label: `G${item.number}`,
          value: item.number
        }))),
    [raidDetails.gates, setPieOptionHandler]
  );

  const setEditModeHandler = useCallback(
    (value: boolean) => {
      setIsEditing(value);
      dispatch(setSelectorState(value));
    },
    [dispatch]
  );

  const resetSelector = useCallback(
    () => {
      setEditModeHandler(false);
      setPieOption(selectorOptions);
      setPieStep(TrackerPieSelectorStepsEnum.PROGRESS);
    },
    [selectorOptions, setEditModeHandler]
  );

  const enableEditingHandler = useCallback(
    () => {
      setTrackerItemSetup({
        raidType: raidDetails.type,
        progress: trackerItem.progress,
        mode: undefined,
        gate: undefined
      });

      setEditModeHandler(true);
    },
    [raidDetails.type, setEditModeHandler, setTrackerItemSetup, trackerItem.progress]
  );

  useEffect(() => ({
      [TrackerPieSelectorStepsEnum.PROGRESS]: () => undefined,
      [TrackerPieSelectorStepsEnum.MODE]: () => goToModes(),
      [TrackerPieSelectorStepsEnum.GATE]: () => goToGates(trackerItemSetup.mode ?? ''),
      [TrackerPieSelectorStepsEnum.SAVE]: () => {
        saveChanges(trackerItemSetup);
        resetSelector();
      }
    })[pieStep](),
    [pieStep, goToModes, goToGates, saveChanges, trackerItemSetup, resetSelector]
  );

  return {
    isEditing,
    pieOption,
    pieStep,
    handleTrackerChange,
    enableEditingHandler,
    resetSelector
  };
};

export default TrackerPieSelectorOptimizer;
