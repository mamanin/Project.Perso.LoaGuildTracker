import { Box, Typography } from '@mui/material';
import { type ReactElement, type RefObject, useEffect, useEffectEvent, useState } from 'react';
import { useDispatch } from 'react-redux';
import ClickHandler from '@/components/shared/ClickHandler.tsx';
import colorConfig from '@/core/configs/colorConfig.ts';
import zIndexConfig from '@/core/configs/zIndexConfig.ts';
import useCenteredPosition from '@/core/hooks/shared/centeredPositionHook.ts';
import type RaidModel from '@/core/models/config/RaidModel.ts';
import type CharacterTrackerOptionsModel from '@/core/models/tracker/CharacterTrackerOptionsModel.ts';
import type PieOptionModel from '@/core/models/tracker/PieOptonModel.ts';
import type ProgressOptionModel from '@/core/models/tracker/ProgressOptionModel.ts';
import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';
import type TrackerItemSetupModel from '@/core/models/tracker/TrackerItemSetupModel.ts';
import { initialTrackerItemSetupModel } from '@/core/models/tracker/TrackerItemSetupModel.ts';
import TrackerPieSelectorStepsEnum from '@/core/models/tracker/TrackerPieSelectorStepsEnum.ts';
import { setSelectorState } from '@/core/stores/features/trackerStateSlice.ts';

type TrackerPieSelectorProps = {
  selectorRef: RefObject<HTMLDivElement | null>;
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
  selectorOptions: ProgressOptionModel[];

  children: (
    isEditing: boolean,
    trackerItem: TrackerItemModel,
    option?: ProgressOptionModel,
    enableEditingHandler?: () => void,
  ) => ReactElement | undefined;
};

type TrackerSelectorProps = TrackerPieSelectorProps & { options: CharacterTrackerOptionsModel };

const TrackerSelector = (props: TrackerSelectorProps) =>
  !props.options.isEditable ? (
    props.children(
      false,
      props.trackerItem,
      props.selectorOptions.find(item => item.value === props.trackerItem.progress),
    )
  ) : (
    <TrackerPieSelector {...props} />
  );

const TrackerPieSelector = (props: TrackerPieSelectorProps) => {
  const {
    isEditing,
    options,
    itemSetup,
    progressOptions,
    handleTrackerChange,
    enableEditingHandler,
    closeSelector,
  } = useTrackerPieSelector(
    props.raidDetails,
    props.trackerItem,
    props.saveChanges,
    props.selectorOptions,
  );

  const { centerPoint } = useCenteredPosition(isEditing, props.selectorRef);

  return (
    <>
      {props.children(isEditing, itemSetup, progressOptions, enableEditingHandler)}

      {isEditing
        && centerPoint
        && options.map((item, index) => (
          <Box
            className={'pointer-events-none fixed h-[180px] w-[180px]'}
            key={item.label}
            sx={{
              ...centerPoint,
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
              transform: `translate(-50%, -50%) rotate(${index * (360 / options.length)}deg)`,
              zIndex: zIndexConfig.pieSelector.zIndex,
            }}>
            <Box
              className='pointer-events-auto absolute h-[100%] w-[100%]'
              onClick={() => handleTrackerChange(item.value)}
              sx={{
                '&:hover': { backgroundColor: colorConfig.app.backgroundColorLight },
                backgroundColor: colorConfig.app.backgroundColorLighter,
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${360 / options.length}deg)`,
              }}
            />
            <Box
              className='absolute top-[10%] left-[10%] h-[80%] w-[80%] text-center'
              sx={{ transform: `rotate(${360 / options.length - 360 / options.length / 2}deg)` }}>
              <Typography
                sx={{
                  color: item.labelColor ?? colorConfig.colors.white,
                  transform: `rotate(-${(360 / options.length) - (360 / options.length / 2) + index * (360 / options.length)}deg)`,
                }}
                variant='subtitle2'>
                {item.label}
              </Typography>
            </Box>
          </Box>
        ))}

      {isEditing && (
        <ClickHandler
          handleClick={closeSelector}
          zIndex={zIndexConfig.pieSelector.outsideClickHandler.zIndex}
        />
      )}
    </>
  );
};

const useTrackerPieSelector = (
  raidDetails: RaidModel,
  trackerItem: TrackerItemModel,
  saveChanges: (value: TrackerItemModel) => void,
  selectorOptions: ProgressOptionModel[],
) => {
  const dispatch = useDispatch();
  const [isEditing, setIsEditing] = useState<boolean>(false);
  const [step, setStep] = useState<TrackerPieSelectorStepsEnum>(
    TrackerPieSelectorStepsEnum.PROGRESS,
  );
  const [options, setOptions] = useState<PieOptionModel[]>(selectorOptions);
  const [itemSetup, setItemSetup] = useState<TrackerItemSetupModel>({
    ...trackerItem,
    hasChanged: false,
  });

  const progressOptions = selectorOptions.find(
    item => item.value === (itemSetup.progress ?? trackerItem.progress),
  );

  const setEditModeHandler = (value: boolean) => {
    setIsEditing(value);
    dispatch(setSelectorState(value));
  };

  const handleTrackerChange = (value: string | number) =>
    setItemSetup(prevState => ({
      ...prevState,
      [TrackerPieSelectorStepsEnum[step].toLowerCase()]: value,
      hasChanged: true,
    }));

  const setPieOptionHandler = (options: PieOptionModel[]) => {
    if (options.length === 1) {
      handleTrackerChange(options[0].value);
      return;
    }

    setOptions(options);
  };

  const enableEditingHandler = () => {
    setItemSetup(prev => ({ ...prev, ...initialTrackerItemSetupModel }));
    setEditModeHandler(true);
  };

  const resetSelector = () => {
    setEditModeHandler(false);
    setStep(TrackerPieSelectorStepsEnum.PROGRESS);
  };

  const closeSelector = () => {
    resetSelector();
    setItemSetup({ ...trackerItem, hasChanged: false });
  };

  useEffect(
    () =>
      setStep(prev =>
        itemSetup.hasChanged
          ? prev === progressOptions?.lastStep
            ? TrackerPieSelectorStepsEnum.SAVE
            : prev + 1
          : TrackerPieSelectorStepsEnum.PROGRESS,
      ),
    [itemSetup, progressOptions?.lastStep],
  );

  const setProgress = useEffectEvent((opts: ProgressOptionModel[]) => setPieOptionHandler(opts));

  const setMode = useEffectEvent(() =>
    setPieOptionHandler(Object.keys(raidDetails.gates).map(mode => ({ label: mode, value: mode }))),
  );

  const setGate = useEffectEvent(() =>
    setPieOptionHandler(
      raidDetails.gates[itemSetup.mode as string].map(item => ({
        label: `G${item.number}`,
        value: item.number,
      })),
    ),
  );

  const saveItem = useEffectEvent(() => {
    resetSelector();
    saveChanges(itemSetup);
  });

  useEffect(
    () =>
      ({
        [TrackerPieSelectorStepsEnum.PROGRESS]: () => setProgress(selectorOptions),
        [TrackerPieSelectorStepsEnum.MODE]: setMode,
        [TrackerPieSelectorStepsEnum.GATE]: setGate,
        [TrackerPieSelectorStepsEnum.SAVE]: saveItem,
      })[step](),
    [step, selectorOptions],
  );

  return {
    closeSelector,
    enableEditingHandler,
    handleTrackerChange,
    isEditing,
    itemSetup,
    options,
    progressOptions,
  };
};

export default TrackerSelector;
