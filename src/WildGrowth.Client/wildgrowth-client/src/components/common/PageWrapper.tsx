import { ReactNode, useEffect } from 'react';
import { useDispatch } from 'react-redux';
import { setPageViewState } from '../../core/stores/features/appStateSlice';

type Props = {
  state?: string;
  children: ReactNode;
};

const PageWrapper = (props: Props) => {
  usePageWrapper(props.state);

  return props.children;
};

const usePageWrapper = (state?: string) => {
  const dispatch = useDispatch();

  useEffect(() => {
    if (!state)
      return;

    dispatch(setPageViewState(state));
  }, [dispatch, state]);
};

export default PageWrapper;
