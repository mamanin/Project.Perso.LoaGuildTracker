import { ReactNode, useEffect } from 'react';
import { useDispatch } from 'react-redux';
import { setPageView } from '../../core/stores/features/appStateSlice';

type Props = {
  state?: string,
  children: ReactNode;
};

const PageWrapper = (props: Props) => {
  const dispatch = useDispatch();

  useEffect(() => {
    if (props.state) {
      dispatch(setPageView(props.state));
    }
  }, [dispatch, props]);

  return (
    <>{props.children}</>
  );
};

export default PageWrapper;
