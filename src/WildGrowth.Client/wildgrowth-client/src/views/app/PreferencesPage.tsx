import { Box } from "@mui/material";
import useFetchResetTracker from "../../core/hooks/preferences/fetchResetTrackerHook.ts";
import ResetTrackerTable from "../../components/features/preferences/ResetTrackerTable.tsx";

const PreferencesPage = () => {
  const { isTrackerLoading } = usePreferencesPage();

  return (
    <Box className={'w-full h-full p-3 overflow-auto flex flex-col gap-8'}>
      {
        !isTrackerLoading && <ResetTrackerTable/>
      }
    </Box>
  );
};

const usePreferencesPage = () => {
  const { isLoading: isTrackerLoading } = useFetchResetTracker();

  return {
    isTrackerLoading
  };
};

export default PreferencesPage;
