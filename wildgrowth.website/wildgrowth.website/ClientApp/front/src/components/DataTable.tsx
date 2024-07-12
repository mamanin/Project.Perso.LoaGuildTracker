import React from 'react';

// Définir une interface pour les données du tableau
interface Data {
  id: number;
  name: string;
  age: number;
}

// Définir les props pour le composant DataTable
interface DataTableProps {
  data: Data[];
}

const DataTable: React.FC<DataTableProps> = ({ data }) => {
  return (
    <div>
      <h1>Data Table</h1>
      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Age</th>
          </tr>
        </thead>
        <tbody>
          {data.map((item) => (
            <tr key={item.id}>
              <td>{item.id}</td>
              <td>{item.name}</td>
              <td>{item.age}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default DataTable;