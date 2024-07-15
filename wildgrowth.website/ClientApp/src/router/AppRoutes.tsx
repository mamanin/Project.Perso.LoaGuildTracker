import { Navigate, Route, Routes } from 'react-router-dom'
import TablePage from '../components/TablePage'


function AppRoutes() {
  return (
    <Routes>
      <Route element={<TablePage />}>
      </Route>
    </Routes>
  )
}

export default AppRoutes
