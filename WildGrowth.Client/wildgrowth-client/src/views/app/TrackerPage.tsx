import { Box } from '@mui/material';

const TrackerPage = () => {
  // const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  // const [isLoading, setIsLoading] = useState<boolean>(false);
  // const [guildId] = useState<string>("b4d7dfe5-b973-403f-b258-3fe32410af65"); // TODO: get from store
  //
  // const dispatch = useDispatch();

  // useLayoutEffect(() => {
  //   guildService
  //     .getGuildTrackers(guildId)
  //     .then((guildTrackers) => dispatch(setRosterCharacters(guildTrackers[0]!.characters)))
  //     .finally(() => setIsLoading(false));
  //
  //   return () => setIsLoading(true);
  // }, [guildId]);

  return (
    <Box
      className={'w-full h-full p-3'}
      // sx={{
      //   overflow: isSelecting ? 'visible' : 'auto'
      // }}
    >
      TODO
      {/*{*/}
      {/*  isLoading*/}
      {/*    ? <Loader/>*/}
      {/*    : <TrackerTable/>*/}
      {/*}*/}
    </Box>
  );
};

export default TrackerPage;
