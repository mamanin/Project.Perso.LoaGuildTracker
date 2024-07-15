// import { Routes, Route, Link } from 'react-router-dom';
import './App.css'
// import Home from './pages/Home';
// import About from './pages/About';
// import Menu from './components/menu/Menu';
// import React from 'react';
import { useMsal } from '@azure/msal-react';
// import { loginRequest } from './authConfig';

// function App() {
//   return (
//     <div>
//       <Menu/>
//       <Routes>
//         <Route path="/" element={<Home />} />
//         <Route path="/about" element={<About />} />
//       </Routes>
//     </div>
//   )
// }

// export default App

const App = () => {
  const { instance, accounts } = useMsal();

  const handleLogin = () => {
    instance.loginPopup().catch(e => {
      console.error(e);
    });
  };

  return (
    <div>
      <h1>Bienvenue dans mon application React avec Azure AD B2C</h1>
      {accounts.length > 0 ? (
        <p>Bienvenue, {accounts[0].username}</p>
      ) : (
        <button onClick={handleLogin}>Se connecter</button>
      )}
    </div>
  );
};


export default App;