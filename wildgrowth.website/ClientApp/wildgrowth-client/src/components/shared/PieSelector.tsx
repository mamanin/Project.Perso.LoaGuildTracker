import * as React from 'react';
import { Box } from '@mui/material';

const PieSelector = () => {
  const itemsmMock = [
    ['1', '2', '3'],
    ['4', '5', '6', '7'],
    ['8', '9']
  ];


  console.log(itemsmMock[0].length);
  return (
    <Box
      className={"relative"}>
      {
        itemsmMock[1].map((item, index) => (
          <Box
            key={index}
            className={'absolute w-[150px] h-[150px]'}
            sx={{
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
              transform: `rotate(${(index) * (360 / itemsmMock[1].length)}deg)`
            }}>
            <Box
              className="absolute w-[150px] h-[150px]"
              sx={{
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${(360 / itemsmMock[1].length)}deg)`,
                backgroundColor: 'red',
                '&:hover': {
                  backgroundColor: 'blue'
                }
              }}>
              {item}
            </Box>
          </Box>
        ))
      }
    </Box>
  );
};

export default PieSelector;
