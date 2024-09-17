import * as React from 'react';
import { useEffect, useState } from 'react';
import { Box, Typography } from '@mui/material';
import colorConfig from '../../core/configs/colorConfig.ts';
import advancementOptions from '../../core/options/advancementOptions.ts';
import TrackerItemModel from '../../core/models/tracker/TrackerItemModel.ts';
import AdvancementOptionModel from '../../core/models/tracker/AdvancementOptionModel.ts';
import PieSelectorStepsEnum from '../../core/models/tracker/PieSelectorStepsEnum.ts';
import colorUtil from '../../core/utils/colorUtil.ts';
import ClickHandler from './ClickHandler.tsx';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';
import PieOptionModel from '../../core/models/tracker/PieOptonModel.ts';

type PieSelectorProps = {
  raidDetails: any; // TODO : create a model
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
};

const PieSelector = (props: PieSelectorProps) => {
  const [editMode, setEditMode] = useState<boolean>(false);
  const [pieStep, setPieStep] = useState<PieSelectorStepsEnum>(PieSelectorStepsEnum.ADVANCEMENT);
  const [trackerItemSetup, setTrackerItemSetup] = useState<TrackerItemModel>({ ...props.trackerItem });
  const [pieOption, setPieOption] = useState<Array<PieOptionModel>>(advancementOptions);
  const [advancementOption, setAdvancementOption] = useState<AdvancementOptionModel | undefined>(undefined);

  const modes = Object.keys(props.raidDetails.Gates).map((mode) => {
    return {
      label: mode,
      value: mode
    }
  });

  useEffect(() => {
    setAdvancementOption(advancementOptions.find((item) => item.value === trackerItemSetup.advancement));

    switch (pieStep) {
      case PieSelectorStepsEnum.MODE:
        goToModes();
        break;
      case PieSelectorStepsEnum.GATE:
        goToGates(trackerItemSetup.mode);
        break;
      case PieSelectorStepsEnum.SAVE:
        saveChanges();
        break;
      default:
        break;
    }
  }, [trackerItemSetup]);

  const handleRaidTrackerChange = (currentStep: PieSelectorStepsEnum, value) => {
    setPieStep((prevState) => {
      if (currentStep === PieSelectorStepsEnum.ADVANCEMENT && (advancementOptions.find((item) => item.value === value)!.isIgnored ?? false))
        return PieSelectorStepsEnum.SAVE;

      if (currentStep === PieSelectorStepsEnum.MODE && (advancementOptions.find((item) => item.value === trackerItemSetup.advancement)!.isStopped ?? false))
        return PieSelectorStepsEnum.SAVE;

      return  prevState + 1;
    });

    setTrackerItemSetup((prevState) => ({
      ...prevState,
      [PieSelectorStepsEnum[pieStep].toLowerCase()]: value
    }));
  }

  const goToModes = () =>
    setPieOption(modes);

  const goToGates = (value) =>
    setPieOption(props.raidDetails.Gates[value].map((item) =>({
      label: `Gate ${item.Number}`,
      value: item.Number
    })));

  const saveChanges = () => {
    props.saveChanges(trackerItemSetup);
    resetSelector();
  }

  const resetSelector = () => {
    setEditMode(false);
    setPieOption(advancementOptions);
    setPieStep(PieSelectorStepsEnum.ADVANCEMENT)
  }

  const initEditModeHandler = () => {
    setTrackerItemSetup({
      advancement: props.trackerItem.advancement,
      mode: undefined,
      gate: undefined
    });
    setEditMode(true);
  }

  const outsideClickHandler = () => {
    setTrackerItemSetup({ ...props.trackerItem });
    resetSelector();
  }

  return trackerItemSetup && advancementOption && (
    <>
      <Box
        className={'relative w-fit'}
        sx={{
          zIndex: zIndexConfig.pieSelector.zIndex
        }}>

        <Box
          className={'relative whitespace-nowrap px-2 py-0.5 rounded-xl z-[1400] min-w-[4.5rem] flex justify-center ' + (!editMode ? 'clickable' : 'max-w-[5rem]')}
          onClick={() => !editMode ? initEditModeHandler() : undefined}
          sx={{
            zIndex: zIndexConfig.pieSelector.button.zIndex,
            backgroundColor: advancementOption.color
          }}>
          <Typography
            variant='body2'
            className={'overflow-hidden text-ellipsis'}
            sx={{
              color: colorUtil.pickTextColorBasedOnBgColor(advancementOption.color, '#fff', '#000')
            }}>
            { trackerItemSetup.mode ?? '' } { advancementOption.label } { trackerItemSetup.gate ? 'G' + trackerItemSetup.gate : '' }
          </Typography>
        </Box>

        {
          editMode && pieOption.map((item, index) => (
            <Box
              key={index}
              className={'absolute pointer-events-none w-[180px] h-[180px] top-[50%] left-[50%] z-[1300]'}
              sx={{
                borderRadius: '100%',
                clipPath: 'rect(0 100% 100% 50%)',
                transform: `translate(-50%, -50%) rotate(${(index) * (360 / pieOption.length)}deg)`
              }}>
              <Box
                onClick={() => handleRaidTrackerChange(pieStep, item.value)}
                className='test absolute pointer-events-auto w-[100%] h-[100%]'
                sx={{
                  borderRadius: '100%',
                  clipPath: 'rect(0 50% 100% 0)',
                  transform: `rotate(${(360 / pieOption.length)}deg)`,
                  backgroundColor: colorConfig.app.selectedBackgroundColor,
                  '&:hover': {
                    backgroundColor: colorConfig.app.hoverBackgroundColor
                  }
                }}>
              </Box>
              <Box
                className='absolute w-[80%] h-[80%] top-[10%] left-[10%] text-center'
                sx={{
                  transform: `rotate(${(360 / pieOption.length) - ((360 / pieOption.length) / 2)}deg)`
                }}>
                <Typography
                  variant='body2'
                  sx={{
                    transform: `rotate(-${(360 / pieOption.length) - ((360 / pieOption.length) / 2) + (index * (360 / pieOption.length))}deg)`,
                  }}>
                  { item.label }
                </Typography>
              </Box>
            </Box>
          ))
        }
      </Box>


      {
        editMode && (
          <ClickHandler
            zIndex={zIndexConfig.pieSelector.outsideClickHandler.zIndex}
            handleClick={outsideClickHandler} />
        )
      }
    </>
  );
};

export default PieSelector;
