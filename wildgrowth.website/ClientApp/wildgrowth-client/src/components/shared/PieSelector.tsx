import * as React from 'react';
import { Box, Typography } from '@mui/material';

const PieSelector = () => {
  const itemsmMock = [
    // ['1', '2', '3'],
    ['4', '5', '6', '7', '8'],
    ['8', '9']
  ];

  return (
    <Box
      className={"relative'"}>
      {
        itemsmMock[0].map((item, index) => (
          <Box
            key={index}
            className={'absolute w-[150px] h-[150px]'}
            sx={{
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
              transform: `rotate(${(index) * (360 / itemsmMock[0].length)}deg)`,
              pointerEvents: 'none'
            }}>
            <Box
              onClick={() => console.log('clicked', index)}
              className="absolute w-[100%] h-[100%]"
              sx={{
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${(360 / itemsmMock[0].length)}deg)`,
                pointerEvents: 'auto',
                backgroundColor: 'red',
                '&:hover': {
                  backgroundColor: 'blue'
                },
                display: 'block',
              }}>
            </Box>
            <Box
              className="absolute w-[80%] h-[80%]"
              sx={{
                top: '10%',
                left: '10%',
                width: 'fit-content',
                textAlign: 'center',
                transform: `rotate(${(360 / itemsmMock[0].length) - ((360 / itemsmMock[0].length) / 2)}deg)`,
              }}>
              <Typography
                sx={{
                  transform: `rotate(-${(360 / itemsmMock[0].length) - ((360 / itemsmMock[0].length) / 2) + (index) * (360 / itemsmMock[0].length)}deg)`,
                }}>
                G{ item }
              </Typography>
            </Box>
          </Box>
        ))
      }
    </Box>
  );
};

export default PieSelector;
