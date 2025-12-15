import { RouterProvider } from 'react-router';
import useAxios from '@/core/hooks/common/axiosHook.ts';
import routes from '@/core/routes';

const App = () => {
  // const { canRender } = useAppGuard();
  useAxios();

  return <RouterProvider router={routes} />;
};

export default App;
