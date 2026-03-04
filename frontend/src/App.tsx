import { RouterProvider } from 'react-router-dom';
import { router } from './app/router';
import { useAuthStore } from './app/store/auth.store';
import { useEffect } from 'react';

function App() {
  const checkAuth = useAuthStore((state) => state.checkAuth);

  useEffect(() => {
    checkAuth();
  }, [checkAuth]);

  return <RouterProvider router={router} />;
}

export default App;
