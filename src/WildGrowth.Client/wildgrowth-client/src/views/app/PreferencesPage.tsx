import ResetTrackerTable from "@/components/features/preferences/ResetTrackerTable";
import useFetchResetTracker from "@/core/hooks/app/preferences/fetchResetTrackerHook.ts";
import { Box } from "@mui/material";

const PreferencesPage = () => {
  const { isLoading: isTrackerLoading } = useFetchResetTracker();

  return (
    <Box className={'w-full h-full p-3 overflow-auto flex flex-col gap-8'}>
      {
        !isTrackerLoading && <ResetTrackerTable/>
      }
    </Box>
  );
};

export default PreferencesPage;
