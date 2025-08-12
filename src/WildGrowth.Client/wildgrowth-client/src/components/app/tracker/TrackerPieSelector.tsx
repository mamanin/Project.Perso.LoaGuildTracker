import ClickHandler from "@/components/shared/ClickHandler.tsx";
import colorConfig from "@/core/configs/colorConfig.ts";
import zIndexConfig from "@/core/configs/zIndexConfig.ts";
import useCenteredPosition from "@/core/hooks/shared/centeredPositionHook.ts";
import RaidModel from "@/core/models/config/RaidModel.ts";
import CharacterTrackerOptionsModel from "@/core/models/tracker/CharacterTrackerOptionsModel.ts";
import PieOptionModel from "@/core/models/tracker/PieOptonModel.ts";
import ProgressOptionModel from "@/core/models/tracker/ProgressOptionModel.ts";
import TrackerItemModel from "@/core/models/tracker/TrackerItemModel.ts";
import TrackerItemSetupModel, { resetTrackerItemSetupModel } from "@/core/models/tracker/TrackerItemSetupModel.ts";
import TrackerPieSelectorStepsEnum from "@/core/models/tracker/TrackerPieSelectorStepsEnum.ts";
import { setSelectorState } from "@/core/stores/features/trackerStateSlice.ts";
import { Box, Typography } from "@mui/material";
import { ReactElement, RefObject, useEffect, useState } from "react";
import { useDispatch } from "react-redux";

type TrackerPieSelectorProps = {
  selectorRef: RefObject<HTMLDivElement | null>;
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
  selectorOptions: ProgressOptionModel[];

  children: (isEditing: boolean, trackerItem: TrackerItemModel, option?: ProgressOptionModel, enableEditingHandler?: () => void) => ReactElement | undefined;
}

type TrackerPieSelectorOptimizerProps = TrackerPieSelectorProps & {
  options: CharacterTrackerOptionsModel;
}

const TrackerPieSelectorOptimizer = (props: TrackerPieSelectorOptimizerProps) =>
  !props.options.isEditable
    ? props.children(false, props.trackerItem, props.selectorOptions.find((item) => item.value === props.trackerItem.progress))
    : <TrackerPieSelector {...props}/>;

const TrackerPieSelector = (props: TrackerPieSelectorProps) => {
  const {
    isEditing, options, itemSetup, progressOptions, handleTrackerChange, enableEditingHandler, closeSelector
  } = useTrackerPieSelector(props.raidDetails, props.trackerItem, props.saveChanges, props.selectorOptions);

  const { centerPoint } = useCenteredPosition(isEditing, props.selectorRef);

  return (
    <>
      {
        props.children(isEditing, itemSetup, progressOptions, enableEditingHandler)
      }

      {
        isEditing && centerPoint && options.map((item, index) => (
          <Box
            key={index}
            className={'fixed pointer-events-none w-[180px] h-[180px]'}
            sx={{
              ...centerPoint,
              zIndex: zIndexConfig.pieSelector.zIndex,
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
              transform: `translate(-50%, -50%) rotate(${(index) * (360 / options.length)}deg)`
            }}>
            <Box
              onClick={() => handleTrackerChange(item.value)}
              className="absolute pointer-events-auto w-[100%] h-[100%]"
              sx={{
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${(360 / options.length)}deg)`,
                backgroundColor: colorConfig.app.backgroundColorLighter,
                '&:hover': {
                  backgroundColor: colorConfig.app.backgroundColorLight
                }
              }}>
            </Box>
            <Box
              className="absolute w-[80%] h-[80%] top-[10%] left-[10%] text-center"
              sx={{
                transform: `rotate(${(360 / options.length) - ((360 / options.length) / 2)}deg)`
              }}>
              <Typography
                variant="subtitle2"
                sx={{
                  color: item.labelColor ?? colorConfig.colors.white,
                  transform: `rotate(-${(360 / options.length) - ((360 / options.length) / 2) + (index * (360 / options.length))}deg)`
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
            handleClick={closeSelector}/>
        )
      }
    </>
  );
};

const useTrackerPieSelector = (
  raidDetails: RaidModel,
  trackerItem: TrackerItemModel,
  saveChanges: (value: TrackerItemModel) => void,
  selectorOptions: ProgressOptionModel[]
) => {
  const dispatch = useDispatch();
  const [isEditing, setIsEditing] = useState<boolean>(false);
  const [step, setStep] = useState<TrackerPieSelectorStepsEnum>(TrackerPieSelectorStepsEnum.PROGRESS);
  const [options, setOptions] = useState<PieOptionModel[]>(selectorOptions);
  const [itemSetup, setItemSetup] = useState<TrackerItemSetupModel>({
    ...trackerItem,
    hasChanged: false
  });

  const progressOptions = selectorOptions.find(
    (item) => item.value === (itemSetup.progress ?? trackerItem.progress));

  const setEditModeHandler = (value: boolean) => {
    setIsEditing(value);
    dispatch(setSelectorState(value));
  };

  const handleTrackerChange = (value: string | number) =>
    setItemSetup((prevState) => ({
        ...prevState,
        [TrackerPieSelectorStepsEnum[step].toLowerCase()]: value,
        hasChanged: true
      })
    );

  const setPieOptionHandler = (options: PieOptionModel[]) => {
    if (options.length === 1) {
      handleTrackerChange(options[0].value);
      return;
    }

    setOptions(options);
  };

  const goToModesHandler = () => setPieOptionHandler(
    Object
      .keys(raidDetails.gates)
      .map((mode) => ({
        label: mode,
        value: mode
      })));

  const goToGatesHandler = () => setPieOptionHandler(
    raidDetails.gates[itemSetup.mode!]
      .map((item) => ({
        label: `G${item.number}`,
        value: item.number
      })));

  const resetSelector = () => {
    setEditModeHandler(false);
    setStep(TrackerPieSelectorStepsEnum.PROGRESS);
  };

  const enableEditingHandler = () => {
    setItemSetup(prev => ({
      ...prev,
      ...resetTrackerItemSetupModel
    }));

    setEditModeHandler(true);
  };

  const saveChangesHandler = () => {
    resetSelector();
    saveChanges(itemSetup);
  };

  const closeSelector = () => {
    resetSelector();
    setItemSetup({
      ...trackerItem,
      hasChanged: false
    });
  };

  useEffect(
    () => setStep(prev => itemSetup.hasChanged
      ? (prev === progressOptions?.lastStep ? TrackerPieSelectorStepsEnum.SAVE : prev + 1)
      : TrackerPieSelectorStepsEnum.PROGRESS
    ),
    [itemSetup, progressOptions?.lastStep]
  );

  useEffect(() =>
      ({
        [TrackerPieSelectorStepsEnum.PROGRESS]: () => setPieOptionHandler(selectorOptions),
        [TrackerPieSelectorStepsEnum.MODE]: goToModesHandler,
        [TrackerPieSelectorStepsEnum.GATE]: goToGatesHandler,
        [TrackerPieSelectorStepsEnum.SAVE]: saveChangesHandler
      })[step](),
    [step, selectorOptions]
  );

  return {
    isEditing,
    options,
    itemSetup,
    progressOptions,
    handleTrackerChange,
    enableEditingHandler,
    closeSelector
  };
};

export default TrackerPieSelectorOptimizer;
