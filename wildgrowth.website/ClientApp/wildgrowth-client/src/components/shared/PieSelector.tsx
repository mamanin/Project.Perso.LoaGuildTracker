import * as React from 'react';
import { Box } from '@mui/material';

const PieSelector = () => {
  const itemsmMock = [
    ['1', '2', '3'],
    ['4', '5', '6', '7'],
    ['8', '9']
  ];

  return (
    <Box
      className={"relative h-[150px]"}>
      {
        itemsmMock[0].map((item, index) => (
          <Box
            key={index}
            className={'absolute w-[150px] h-[150px]'}
            sx={{
              borderRadius: '100%',
              clipPath: 'rect(0 100% 100% 50%)',
            }}>
            <Box
              className="absolute w-[150px] h-[150px]"
              sx={{
                borderRadius: '100%',
                clipPath: 'rect(0 50% 100% 0)',
                transform: `rotate(${index * (360 / itemsmMock[0].length)}deg)`,
                backgroundColor: 'red',
                borderColor: 'white'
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

// <div className="pieContainer">
//   <div id="pieSlice1" className="hold">
//     <div className="pie"></div>
//   </div>
//   <div id="pieSlice2" className="hold">
//     <div className="pie"></div>
//   </div>
//   <div id="pieSlice3" className="hold">
//     <div className="pie"></div>
//   </div>
//   <div id="pieSlice4" className="hold">
//     <div className="pie"></div>
//   </div>
//   <div id="pieSlice5" className="hold">
//     <div className="pie"></div>
//   </div>
//   <div id="pieSlice6" className="hold">
//     <div className="pie"></div>
//   </div>
// </div>

// .pieContainer {
//   height: 150px;
//   position: relative;
// }
//
// .pie {
//   position: absolute;
//   width: 150px;
//   height: 150px;
//   border-radius: 100%;
//   clip-path: rect(0 50% 100% 0);
// }
//
// .hold {
//   position: absolute;
//   width: 150px;
//   height: 150px;
//   border-radius: 100%;
//   clip-path: rect(0 100% 100% 50%);
// }
//
// #pieSlice1 .pie {
//   background-color: #1b458b;
//   transform:rotate(40deg);
// }
//
// #pieSlice2 {
//   transform: rotate(40deg);
// }
//
// #pieSlice2 .pie {
//   background-color: #0a0;
//   transform: rotate(60deg);
// }
//
// #pieSlice3 {
//   transform: rotate(90deg);
// }
//
// #pieSlice3 .pie {
//   background-color: #f80;
//   transform: rotate(120deg);
// }
//
// #pieSlice4 {
//   transform: rotate(210deg);
// }
//
// #pieSlice4 .pie {
//   background-color: #08f;
//   transform: rotate(10deg);
// }
//
// #pieSlice5 {
//   transform: rotate(220deg);
// }
//
// #pieSlice5 .pie {
//   background-color: #a04;
//   transform: rotate(70deg);
// }
//
// #pieSlice6 {
//   transform: rotate(290deg);
// }
//
// #pieSlice6 .pie {
//   background-color: #ffd700;
//   transform: rotate(70deg);
// }
//
// .innerCircle {
//   position: absolute;
//   width: 120px;
//   height: 120px;
//   background-color: #444;
//   border-radius: 100%;
//   top: 15px;
//   left: 15px;
//   box-shadow: 0px 0px 8px rgba(0,0,0,0.5) inset;
//   color: white;
// }
// .innerCircle .content {
//   position: absolute;
//   display: block;
//   width: 120px;
//   top: 30px;
//   left: 0;
//   text-align: center;
//   font-size: 14px;
// }