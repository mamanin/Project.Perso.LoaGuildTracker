import { useEffect, useState } from 'react';
import TrackerItemModel from '../../core/models/tracker/TrackerItemModel.ts';
import AdvancementEnum from '../../core/models/tracker/AdvancementEnum.ts';
import PieSelector from './PieSelector.tsx';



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

type PieSelectorManagerProps = {
  trackerItem?: TrackerItemModel
};

const PieSelectorManager = (props: PieSelectorManagerProps) => {
  const [trackerItem, setTrackerItem] = useState<TrackerItemModel>(props.trackerItem ?? {
    advancement: AdvancementEnum.NO
  });

  console.log(props.trackerItem);

  useEffect(() => {
    // TODO : SAVE API CALL
    console.log(trackerItem);
  }, [trackerItem]);

  return (
    <PieSelector
      raidDetails={testBoss}
      trackerItem={trackerItem}
      saveChanges={setTrackerItem}/>
  )
}

export default PieSelectorManager;