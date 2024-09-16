import * as React from 'react';
import { useEffect, useState } from 'react';
import { Box, Typography } from '@mui/material';
import colorConfig from '../../core/configs/colorConfig.ts';
import advancementOptions from '../../core/options/AdvancementOptions.ts';
import RaidTrackerModel from '../../core/models/tracker/RaidTrackerModel.ts';
import AdvancementOptionModel from '../../core/models/tracker/AdvancementOptionModel.ts';
import PieSelectorStepsEnum from '../../core/models/tracker/PieSelectorStepsEnum.ts';
import colorUtil from '../../core/utils/colorUtil.ts';
import ClickHandler from './ClickHandler.tsx';
import zIndexConfig from '../../core/configs/zIndexConfig.ts';
import PieOptionModel from '../../core/models/tracker/PieOptonModel.ts';

type PieSelectorProps = {
  advancement: RaidTrackerModel;
  saveChanges: (value: RaidTrackerModel) => void;
};

// TODO : API call && create a model && save in store && add prop for filter
const testBoss =  JSON.parse(`{
  "Name": "Valtan",
  "Type": "ValtanBoss",
  "ImagePath": "",
  "Gates": {
    "Solo": [
      {
        "Number": 1,
        "Gold": 240,
        "IlvlMin": 1415
      },
      {
        "Number": 2,
        "Gold": 360,
        "IlvlMin": 1415
      }
    ],
    "NM": [
      {
        "Number": 1,
        "Gold": 300,
        "IlvlMin": 1415
      },
      {
        "Number": 2,
        "Gold": 450,
        "IlvlMin": 1415
      }
    ],
    "HM": [
      {
        "Number": 1,
        "Gold": 400,
        "IlvlMin": 1445
      },
      {
        "Number": 2,
        "Gold": 700,
        "IlvlMin": 1445
      }
    ]
  }
}`);

// TODO : retreive this from store
const modes = Object.keys(testBoss.Gates).map((mode) => {
  return {
    label: mode,
    value: mode
  }
});

const PieSelector = (props: PieSelectorProps) => {
  const [editMode, setEditMode] = useState<boolean>(false);
  const [pieStep, setPieStep] = useState<PieSelectorStepsEnum>(PieSelectorStepsEnum.ADVANCEMENT);
  const [raidTrackerSetup, setRaidTrackerSetup] = useState<RaidTrackerModel>({ ...props.advancement });
  const [pieOption, setPieOption] = useState<Array<PieOptionModel>>(advancementOptions);
  const [advancementOption, setAdvancementOption] = useState<AdvancementOptionModel | undefined>(undefined);

  useEffect(() => {
    setAdvancementOption(advancementOptions.find((item) => item.value === raidTrackerSetup.advancement));

    switch (pieStep) {
      case PieSelectorStepsEnum.MODE:
        goToModes();
        break;
      case PieSelectorStepsEnum.GATE:
        goToGates(raidTrackerSetup.mode);
        break;
      case PieSelectorStepsEnum.SAVE:
        saveChanges();
        break;
      default:
        break;
    }
  }, [raidTrackerSetup]);

  const handleRaidTrackerChange = (currentStep: PieSelectorStepsEnum, value) => {
    setPieStep((prevState) => {
      if (currentStep === PieSelectorStepsEnum.ADVANCEMENT && (advancementOptions.find((item) => item.value === value)!.isIgnored ?? false))
        return PieSelectorStepsEnum.SAVE;

      if (currentStep === PieSelectorStepsEnum.MODE && (advancementOptions.find((item) => item.value === raidTrackerSetup.advancement)!.isStopped ?? false))
        return PieSelectorStepsEnum.SAVE;

      return  prevState + 1;
    });

    setRaidTrackerSetup((prevState) => ({
      ...prevState,
      [PieSelectorStepsEnum[pieStep].toLowerCase()]: value
    }));
  }

  const goToModes = () =>
    setPieOption(modes);

  const goToGates = (value) =>
    setPieOption(testBoss.Gates[value].map((item) =>({
      label: `Gate ${item.Number}`,
      value: item.Number
    })));

  const saveChanges = () => {
    props.saveChanges(raidTrackerSetup);
    resetSelector();
  }

  const resetSelector = () => {
    setEditMode(false);
    setPieOption(advancementOptions);
    setPieStep(PieSelectorStepsEnum.ADVANCEMENT)
  }

  const initEditModeHandler = () => {
    setRaidTrackerSetup({
      advancement: props.advancement.advancement,
      mode: undefined,
      gate: undefined
    });
    setEditMode(true);
  }

  const outsideClickHandler = () => {
    setRaidTrackerSetup({ ...props.advancement });
    resetSelector();
  }

  return raidTrackerSetup && advancementOption && (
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
            { raidTrackerSetup.mode ?? '' } { advancementOption.label } { raidTrackerSetup.gate ? 'G' + raidTrackerSetup.gate : '' }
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
