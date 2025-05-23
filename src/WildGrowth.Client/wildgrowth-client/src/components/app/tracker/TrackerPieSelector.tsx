import React, { CSSProperties, Dispatch, SetStateAction, useCallback, useEffect, useState } from "react";
import ProgressOptionModel from "../../../core/models/tracker/ProgressOptionModel.ts";
import TrackerItemModel from "../../../core/models/tracker/TrackerItemModel.ts";
import TrackerPieSelectorStepsEnum from "../../../core/models/tracker/TrackerPieSelectorStepsEnum.ts";
import PieOptionModel from "../../../core/models/tracker/PieOptonModel.ts";
import progressOptions from "../../../core/options/progressOptions.ts";
import { Box, Typography } from "@mui/material";
import zIndexConfig from "../../../core/configs/zIndexConfig.ts";
import colorConfig from "../../../core/configs/colorConfig.ts";
import ClickHandler from "../../shared/ClickHandler.tsx";
import { setOpenSelector } from "../../../core/stores/features/trackerStateSlice.ts";
import RaidModel from "../../../core/models/config/RaidModel.ts";
import { useDispatch } from "react-redux";

type TrackerPieSelectorTestProps = {
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;

  pieLabelRef: React.RefObject<HTMLDivElement | null>;
  trackerItemSetup: TrackerItemModel;
  setTrackerItemSetup: Dispatch<SetStateAction<TrackerItemModel>>;
  advancementOption: ProgressOptionModel;

  children: (isEditing: boolean, enableEditingHandler?: () => void) => React.JSX.Element;
}

type TrackerPieSelectorOptimizerProps = TrackerPieSelectorTestProps & {
  isEditable: boolean;
}

const TrackerPieSelectorOptimizer = (props: TrackerPieSelectorOptimizerProps) =>
  !props.isEditable
    ? props.children(false)
    : <TrackerPieSelector {...props}/>;

const TrackerPieSelector = (props: TrackerPieSelectorTestProps) => {
  const { isEditing, pieOption, pieStep, handleTrackerChange, enableEditingHandler, resetSelector }
    = useTrackerPieSelector(props.raidDetails, props.trackerItem, props.saveChanges, props.trackerItemSetup, props.setTrackerItemSetup);
  const { pieBtnCenterPoint, outsideClickHandler }
    = useTrackerPieSelectorPosition(isEditing, props.trackerItem, props.pieLabelRef, props.setTrackerItemSetup, resetSelector);

  return (
    <>
      {
        props.children(isEditing, enableEditingHandler)
      }

      {
        isEditing && pieBtnCenterPoint && pieOption.map((item, index) => (
          <Box
            key={index}
            className={'fixed pointer-events-none w-[180px] h-[180px]'}
            sx={{
              ...pieBtnCenterPoint,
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
            handleClick={outsideClickHandler}/>
        )
      }
    </>
  );
};

const useTrackerPieSelector = (
  raidDetails: RaidModel,
  trackerItem: TrackerItemModel,
  save: (value: TrackerItemModel) => void,
  trackerItemSetup: TrackerItemModel,
  setTrackerItemSetup: Dispatch<SetStateAction<TrackerItemModel>>,
) => {
  const dispatch = useDispatch();
  const [isEditing, setIsEditing] = useState<boolean>(false);
  const [pieStep, setPieStep] = useState<TrackerPieSelectorStepsEnum>(TrackerPieSelectorStepsEnum.PROGRESS);
  const [pieOption, setPieOption] = useState<PieOptionModel[]>(progressOptions);


  const goToModes = useCallback(
    () => setPieOption(
      Object
        .keys(raidDetails.gates)
        .map((mode) => ({
          label: mode,
          value: mode
        }))),
    [raidDetails.gates]
  );

  const goToGates = useCallback(
    (value: string) => setPieOption(
      raidDetails.gates[value]
        .map((item) => ({
          label: `G${item.number}`,
          value: item.number
        }))),
    [raidDetails.gates]
  );

  const setEditModeHandler = useCallback((value: boolean) => {
    dispatch(setOpenSelector(value));
    setIsEditing(value);
  }, [dispatch]);

  const resetSelector = useCallback(() => {
    setEditModeHandler(false);
    setPieOption(progressOptions);
    setPieStep(TrackerPieSelectorStepsEnum.PROGRESS);
  }, [setEditModeHandler]);

  const saveChanges = useCallback(() => {
    save(trackerItemSetup);
    resetSelector();
  }, [save, trackerItemSetup, resetSelector]);

  useEffect(() => {
    switch (pieStep) {
      case TrackerPieSelectorStepsEnum.MODE:
        goToModes();
        break;
      case TrackerPieSelectorStepsEnum.GATE:
        goToGates(trackerItemSetup.mode ?? '');
        break;
      case TrackerPieSelectorStepsEnum.SAVE:
        saveChanges();
        break;
      default:
        break;
    }
  }, [pieStep, goToModes, goToGates, saveChanges, trackerItemSetup.mode]);

  const handleTrackerChange = useCallback((currentStep: TrackerPieSelectorStepsEnum, value: string | number) => {
    setPieStep((prevState) =>
      currentStep === progressOptions.find((item) =>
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
  }, [pieStep, setTrackerItemSetup, trackerItemSetup.progress]);

  const enableEditingHandler =  useCallback(() => {
    setTrackerItemSetup({
      raidType: raidDetails.type,
      progress: trackerItem.progress,
      mode: undefined,
      gate: undefined
    });
    
    setEditModeHandler(true);
  }, [raidDetails.type, setEditModeHandler, setTrackerItemSetup, trackerItem.progress]);

  return {
    isEditing,
    pieOption,
    pieStep,
    handleTrackerChange,
    enableEditingHandler,
    resetSelector
  }
}

const useTrackerPieSelectorPosition = (
  isEditing: boolean,
  trackerItem: TrackerItemModel,
  pieLabelRef: React.RefObject<HTMLDivElement | null>,
  setTrackerItemSetup: Dispatch<SetStateAction<TrackerItemModel>>,
  resetSelector: () => void
) => {
  const [pieBtnCenterPoint, setPieBtnCenterPoint] = useState<CSSProperties | undefined>(undefined);

  useEffect(() => {
    if (!pieLabelRef.current)
      return;

    const rect = pieLabelRef.current.getBoundingClientRect();

    setPieBtnCenterPoint({
      top: `${rect.top + rect.height / 2}px`,
      left: `${rect.left + rect.width / 2}px`
    });

    return () => setPieBtnCenterPoint(undefined);
  }, [isEditing, pieLabelRef]);

  const outsideClickHandler = useCallback(() => {
    setTrackerItemSetup({ ...trackerItem });
    resetSelector();
  }, [setTrackerItemSetup, trackerItem, resetSelector]);
  
  return {
    pieBtnCenterPoint,
    outsideClickHandler
  }
}

export default TrackerPieSelectorOptimizer;
