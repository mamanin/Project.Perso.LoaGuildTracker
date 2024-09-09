import * as React from 'react';
import { Box, Typography } from '@mui/material';
import colorConfig from '../../core/configs/colorConfig.ts';

const PieSelector = () => {
  const itemsmMock = [
    ['Solo', 'Prog', 'To do', 'Done', 'Jailed', 'No']
  ];

  return (
    <Box
      className={'relative'}>
      {
        itemsmMock[0].map((item, index) => (
          <Box
            key={index}
            className={'absolute w-[200px] h-[200px]'}
            sx={{
              pointerEvents: 'none',
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
              transform: `rotate(${(index) * (360 / itemsmMock[0].length)}deg)`
            }}>
            <Box
              onClick={() => console.log('clicked', index)}
              className='absolute w-[100%] h-[100%]'
              sx={{
                pointerEvents: 'auto',
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${(360 / itemsmMock[0].length)}deg)`,
                backgroundColor: colorConfig.app.selectedBackgroundColor,
                '&:hover': {
                  backgroundColor: colorConfig.app.hoverBackgroundColor
                }
              }}>
            </Box>
            <Box
              className='absolute w-[88%] h-[88%]'
              sx={{
                top: '7%',
                left: '7%',
                width: 'fit-content',
                textAlign: 'center',
                transform: `rotate(${(360 / itemsmMock[0].length) - ((360 / itemsmMock[0].length) / 2)}deg)`
              }}>
              <Typography
                sx={{
                  transform: `rotate(-${(360 / itemsmMock[0].length) - ((360 / itemsmMock[0].length) / 2) + (index) * (360 / itemsmMock[0].length)}deg)`,
                }}>
                { item }
              </Typography>
            </Box>
          </Box>
        ))
      }

      <Box className={'test'}>

      </Box>
    </Box>
  );
};

export default PieSelector;
