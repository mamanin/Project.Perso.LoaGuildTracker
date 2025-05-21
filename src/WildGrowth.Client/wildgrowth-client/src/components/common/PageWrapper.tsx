import { ReactNode, useEffect } from 'react';
import { useDispatch } from 'react-redux';
import { setPageView } from '../../core/stores/features/appStateSlice';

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
    
    dispatch(setPageView(state));
  }, [dispatch, state]);
}

export default PageWrapper;
