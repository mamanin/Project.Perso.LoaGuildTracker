import React from 'react';
import DataTable from './DataTable';

// Exemple de données
const exampleData = [
  { id: 1, name: 'John Doe', age: 28 },
  { id: 2, name: 'Jane Smith', age: 34 },
  { id: 3, name: 'Sam Green', age: 45 },
];

const TablePage: React.FC = () => {
  return (
    <div>
      <h1>Table Page</h1>
      <DataTable data={exampleData} />
    </div>
  );
};

export default TablePage;
