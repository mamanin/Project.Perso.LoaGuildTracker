import { useEffect } from 'react';
import { useDispatch } from 'react-redux';
import { useMatches } from 'react-router';
import type RouteHandleModel from '@/core/models/common/RouteHandleModel.ts';
import { setPageViewState } from '@/core/stores/features/appStateSlice';

const usePageView = () => {
  const dispatch = useDispatch();
  const matches = useMatches();

  const currentRoute = matches[matches.length - 1];

  useEffect(() => {
    const state = (currentRoute.handle as RouteHandleModel)?.state;

    if (!state) return;

    dispatch(setPageViewState(state));
  }, [
    currentRoute.handle,
    dispatch,
  ]);
};

export default usePageView;
