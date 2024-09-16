import { Box } from '@mui/material';
import PieSelector from '../../components/shared/PieSelector.tsx';
import RaidTrackerModel from '../../core/models/tracker/RaidTrackerModel.ts';
import { useEffect, useState } from 'react';
import AdvancementEnum from '../../core/models/tracker/AdvancementEnum.ts';

const TrackerPage = () => {
  const [advancementTest, setAdvancementTest] = useState<RaidTrackerModel>({
    advancement: AdvancementEnum.NO
  });

  useEffect(() => {
    console.log(advancementTest);
  }, [advancementTest]);

  return (
    <Box className={'w-full h-full flex justify-center items-center'}>
      <PieSelector
        advancement={advancementTest}
        saveChanges={setAdvancementTest}/>
    </Box>
  );
};

export default TrackerPage;