import { CSSProperties, useEffect, useRef, useState } from 'react';
import { Box, Typography } from '@mui/material';
import colorConfig from '../../../core/configs/colorConfig.ts';
import progressOptions from '../../../core/options/progressOptions.ts';
import TrackerItemModel from '../../../core/models/tracker/TrackerItemModel.ts';
import ProgressOptionModel from '../../../core/models/tracker/ProgressOptionModel.ts';
import TrackerPieSelectorStepsEnum from '../../../core/models/tracker/TrackerPieSelectorStepsEnum.ts';
import { pickTextColorBasedOnBgColor } from '../../../core/utils/colorUtil.ts';
import ClickHandler from '../../shared/ClickHandler.tsx';
import zIndexConfig from '../../../core/configs/zIndexConfig.ts';
import PieOptionModel from '../../../core/models/tracker/PieOptonModel.ts';
import { useDispatch } from 'react-redux';
import { setOpenSelector } from '../../../core/stores/features/trackerStateSlice.ts';
import RaidModel from '../../../core/models/config/RaidModel.ts';

type TrackerPieSelectorProps = {
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
};

const TrackerPieSelector = (props: TrackerPieSelectorProps) => {
  const dispatch = useDispatch();

  const pieBtnRef = useRef<HTMLDivElement | null>(null);
  const [editMode, setEditMode] = useState<boolean>(false);
  const [pieBtnCenterPoint, setPieBtnCenterPoint] = useState<CSSProperties | undefined>(undefined);
  const [pieStep, setPieStep] = useState<TrackerPieSelectorStepsEnum>(TrackerPieSelectorStepsEnum.PROGRESS);
  const [trackerItemSetup, setTrackerItemSetup] = useState<TrackerItemModel>(props.trackerItem);
  const [pieOption, setPieOption] = useState<PieOptionModel[]>(progressOptions);
  const [advancementOption, setAdvancementOption] = useState<ProgressOptionModel | undefined>(undefined);

  // When the trackerItem prop changes, update the trackerItemSetup state (component isn't re-rendered)
  useEffect(() => setTrackerItemSetup(props.trackerItem), [props.trackerItem]);

  useEffect(() => {
    if (pieBtnRef.current) {
      const rect = pieBtnRef.current!.getBoundingClientRect();
      setPieBtnCenterPoint({
        top: `${rect.top + rect.height / 2}px`,
        left: `${rect.left + rect.width / 2}px`
      });
    }

    return () => setPieBtnCenterPoint(undefined);
  }, [editMode]);

  useEffect(() => {
    setAdvancementOption(progressOptions.find((item) => item.value === trackerItemSetup.progress));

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
  }, [trackerItemSetup]);

  const handleTrackerChange = (currentStep: TrackerPieSelectorStepsEnum, value: string | number) => {
    setPieStep((prevState) =>
      currentStep === progressOptions.find((item) =>
        item.value === (currentStep === TrackerPieSelectorStepsEnum.PROGRESS ? value : trackerItemSetup.progress)
      )!.lastStep
      ? TrackerPieSelectorStepsEnum.SAVE
      : prevState + 1);

    setTrackerItemSetup((prevState) => ({
      ...prevState,
      [TrackerPieSelectorStepsEnum[pieStep].toLowerCase()]: value
    }));
  };

  const goToModes = () =>
    setPieOption(Object.keys(props.raidDetails.gates).map((mode) => ({
      label: mode,
      value: mode
    })));

  const goToGates = (value: string) =>
    setPieOption(props.raidDetails.gates[value].map((item) => ({
      label: `G${item.number}`,
      value: item.number
    })));

  const saveChanges = () => {
    props.saveChanges(trackerItemSetup);
    resetSelector();
  };

  const resetSelector = () => {
    setEditModeHandler(false);
    setPieOption(progressOptions);
    setPieStep(TrackerPieSelectorStepsEnum.PROGRESS);
  };

  const setEditModeHandler = (value: boolean) => {
    dispatch(setOpenSelector(value));
    setEditMode(value);
  };

  const initEditModeHandler = () => {
    setTrackerItemSetup({
      raidType: props.raidDetails.type,
      progress: props.trackerItem.progress,
      mode: undefined,
      gate: undefined
    });
    setEditModeHandler(true);
  };

  const outsideClickHandler = () => {
    setTrackerItemSetup({ ...props.trackerItem });
    resetSelector();
  };

  return trackerItemSetup && advancementOption && (
    <>
      <Box
        ref={pieBtnRef}
        className={'relative whitespace-nowrap px-2 py-[0.03rem] rounded-xl w-full min-w-[5rem] flex justify-center ' + (!editMode
          ? 'clickable' : 'max-w-[5rem]')}
        onClick={() => !editMode ? initEditModeHandler() : undefined}
        sx={{
          outline: editMode ? `0.065rem solid ${colorConfig.colors.white}` : 'none',
          zIndex: editMode ? zIndexConfig.pieSelector.button.zIndex : 1,
          backgroundColor: advancementOption.color
        }}>
        <Typography
          variant="caption"
          className={'overflow-hidden text-ellipsis'}
          sx={{
            color: pickTextColorBasedOnBgColor(advancementOption.color, '#fff', '#000')
          }}>
          {trackerItemSetup.mode ?? ''} {advancementOption.label} {trackerItemSetup.gate ? 'G' + trackerItemSetup.gate : ''}
        </Typography>
      </Box>

      {
        editMode && pieBtnCenterPoint && pieOption.map((item, index) => (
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
        editMode && (
          <ClickHandler
            zIndex={zIndexConfig.pieSelector.outsideClickHandler.zIndex}
            handleClick={outsideClickHandler}/>
        )
      }
    </>
  );
};

export default TrackerPieSelector;
