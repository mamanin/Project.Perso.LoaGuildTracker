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
const modes = Object.keys(testBoss.Gates).map((mode, index) => {
  return {
    label: mode,
    value: index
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
  }, [raidTrackerSetup]);

  const handleRaidTrackerChange = (currentStep: PieSelectorStepsEnum, value: number) => {
    setRaidTrackerSetup((prevState) => ({
      ...prevState,
      [PieSelectorStepsEnum[pieStep].toLowerCase()]: value
    }));

    if (currentStep === PieSelectorStepsEnum.ADVANCEMENT)
      setPieOption(modes);

    else if (currentStep === PieSelectorStepsEnum.MODE)
      setPieOption(testBoss.Gates[modes[value].label].map((item, index) => {
          return {
            label: `Gate ${item.Number}`,
            value: index
          };
        }
      ));

    else if (currentStep === PieSelectorStepsEnum.GATE) {
      props.saveChanges(raidTrackerSetup);
      resetSelector();
      return;
    }

    setPieStep((prevState) => (prevState + 1));
  }

  const resetSelector = () => {
    setEditMode(false);
    setPieOption(advancementOptions);
    setRaidTrackerSetup({ ...props.advancement });
  }

  const outsideClickHandler = () =>
    resetSelector();

  return raidTrackerSetup && advancementOption && (
    <>
      <Box
        className={'relative w-fit'} sx={{zIndex: 99999999}}>

        <Box
          className={'relative clickable whitespace-nowrap px-3 py-0.5 rounded-xl z-[1400]'}
          onClick={() => setEditMode(!editMode)}
          sx={{
            backgroundColor: advancementOption.color
          }}>
          <Typography
            variant='body2'
            className={'overflow-hidden text-ellipsis'}
            sx={{
              color: colorUtil.pickTextColorBasedOnBgColor(advancementOption.color, '#fff', '#000')
            }}>
            { advancementOption.label }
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
                    transform: `rotate(-${(360 / pieOption.length) - ((360 / pieOption.length) / 2) + (index) * (360 / pieOption.length)}deg)`,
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
            zIndex={zIndexConfig.pieSelector.clickHandler.zIndex}
            handleClick={outsideClickHandler} />
        )
      }
    </>
  );
};

export default PieSelector;
