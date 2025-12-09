import axios, { type AxiosError, type AxiosRequestConfig } from 'axios';
import { useEffect } from 'react';
import useMsalService from '@/core/hooks/common/msalServiceHook.ts';

const useAxios = () => {
  const { acquireToken, logout } = useMsalService();

  useEffect(() => {
    axios.defaults.baseURL = import.meta.env.VITE_API_URL;

    axios.interceptors.request.use(
      async config => {
        const token = await acquireToken();

        if (token) config.headers.Authorization = `Bearer ${token}`;

        return config;
      },
      error => {
        return Promise.reject(error);
      },
    );

    axios.interceptors.response.use(
      response => response,
      async (error: AxiosError) => {
        const originalRequest = error.config as AxiosRequestConfig & {
          _retry?: boolean;
        };

        if (error.response?.status === 401 && !originalRequest._retry) {
          originalRequest._retry = true;

          try {
            const token = await acquireToken();

            if (originalRequest.headers) originalRequest.headers.Authorization = `Bearer ${token}`;

            return axios(originalRequest);
          } catch (refreshError) {
            throw new Error(refreshError as string);
          }
        }

        if (originalRequest._retry) await logout();

        throw new Error('Unauthorized access');
      },
    );
  }, [
    acquireToken,
    logout,
  ]);
};

export default useAxios;
