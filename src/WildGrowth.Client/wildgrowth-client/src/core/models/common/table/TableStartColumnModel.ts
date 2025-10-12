import type { ReactElement } from 'react';

type TableStartColumnModel<TStart> = {
  header: ReactElement;
  body: (item: TStart, height: number) => ReactElement;
};

export default TableStartColumnModel;
