import * as React from 'react';
import { useEffect, useState } from 'react';
import { Box, Typography } from '@mui/material';
import colorConfig from '../../core/configs/colorConfig.ts';
import advancementOptions from '../../core/options/AdvancementOptions.ts';
import RaidTrackerModel from '../../core/models/tracker/RaidTrackerModel.ts';
import AdvancementOptionModel from '../../core/models/tracker/AdvancementOptionModel.ts';
import PieSelectorStepsEnum from '../../core/models/tracker/PieSelectorStepsEnum.ts';
import colorUtil from '../../core/utils/colorUtil.ts';

type PieSelectorProps = {
  advancement: RaidTrackerModel;
};

const PieSelector = (props: PieSelectorProps) => {
  const [editMode, setEditMode] = useState<boolean>(false);
  const [pieStep, setPieStep] = useState<PieSelectorStepsEnum>(PieSelectorStepsEnum.ADVANCEMENT);
  const [raidTrackerSetup, setRaidTrackerSetup] = useState<RaidTrackerModel>({ ...props.advancement });
  const [advancementOption, setAdvancementOption] = useState<AdvancementOptionModel | undefined>(undefined);

  useEffect(() => {
    setAdvancementOption(advancementOptions.find((item) => item.value === raidTrackerSetup.advancement));
  }, [raidTrackerSetup]);

  useEffect(() => {
    setPieStep(PieSelectorStepsEnum.ADVANCEMENT);
  }, [editMode]);

  useEffect(() => {
    console.log(pieStep);
  }, [pieStep]);

  const handleRaidTrackerChange = (currentStep: string, value) => {
    setRaidTrackerSetup((prevState) => ({
      ...prevState,
      [currentStep]: value
    }));

    if (pieStep === PieSelectorStepsEnum.GATE) {
      // Save the raid tracker setup
      setEditMode(false);
      return;
    }

    setPieStep((prevState) => (prevState + 1));
  }

  return raidTrackerSetup && advancementOption && (
    <Box
      className={'relative w-fit'}>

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
        editMode && advancementOptions.map((item, index) => (
          <Box
            key={index}
            className={'absolute pointer-events-none w-[180px] h-[180px] top-[50%] left-[50%] z-[1300]'}
            sx={{
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
              transform: `translate(-50%, -50%) rotate(${(index) * (360 / advancementOptions.length)}deg)`
            }}>
            <Box
              onClick={() => handleRaidTrackerChange(PieSelectorStepsEnum[pieStep].toLowerCase(), item.value)}
              className='test absolute pointer-events-auto w-[100%] h-[100%]'
              sx={{
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${(360 / advancementOptions.length)}deg)`,
                backgroundColor: colorConfig.app.selectedBackgroundColor,
                '&:hover': {
                  backgroundColor: colorConfig.app.hoverBackgroundColor
                }
              }}>
            </Box>
            <Box
              className='absolute w-[80%] h-[80%] top-[10%] left-[10%] text-center'
              sx={{
                transform: `rotate(${(360 / advancementOptions.length) - ((360 / advancementOptions.length) / 2)}deg)`
              }}>
              <Typography
                variant='body2'
                sx={{
                  transform: `rotate(-${(360 / advancementOptions.length) - ((360 / advancementOptions.length) / 2) + (index) * (360 / advancementOptions.length)}deg)`,
                }}>
                { item.label }
              </Typography>
            </Box>
          </Box>
        ))
      }
    </Box>
  );
};

export default PieSelector;
