import { RouterProvider } from 'react-router';
import useAxios from '@/core/hooks/common/axiosHook.ts';
import routes from '@/core/routes';

const App = () => {
  useAxios();

  return <RouterProvider router={routes} />;
};

export default App;
