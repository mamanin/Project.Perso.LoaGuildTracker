import { useState } from 'react';
import TrackerItemModel from '../../../core/models/tracker/TrackerItemModel.ts';
import AdvancementEnum from '../../../core/models/tracker/AdvancementEnum.ts';
import TrackerPieSelector from './TrackerPieSelector.tsx';

// TODO : API call && create a model && save in store && add prop for filter
const testBoss = JSON.parse(`{
  "Name": "Valtan",
  "Type": "ValtanBoss",
  "ImagePath": "",
  "Gates": {
    "Solo": [
      {
        "Number": 1,
        "Gold": 240,
        "iLvlMin": 1415
      },
      {
        "Number": 2,
        "Gold": 360,
        "iLvlMin": 1415
      }
    ],
    "NM": [
      {
        "Number": 1,
        "Gold": 300,
        "iLvlMin": 1415
      },
      {
        "Number": 2,
        "Gold": 450,
        "iLvlMin": 1415
      }
    ],
    "HM": [
      {
        "Number": 1,
        "Gold": 400,
        "iLvlMin": 1445
      },
      {
        "Number": 2,
        "Gold": 700,
        "iLvlMin": 1445
      }
    ]
  }
}`);

type TrackerPieSelectorManagerProps = {
  trackerItem?: TrackerItemModel
};

const TrackerPieSelectorManager = (props: TrackerPieSelectorManagerProps) => {
  const [trackerItem, setTrackerItem] = useState<TrackerItemModel>(props.trackerItem ?? {
    advancement: AdvancementEnum.NO
  });

  return (
    <TrackerPieSelector
      raidDetails={testBoss}
      trackerItem={trackerItem}
      saveChanges={setTrackerItem}/>
  );
};

export default TrackerPieSelectorManager;