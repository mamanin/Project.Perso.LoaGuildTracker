import useMsalService from "./msalServiceHook.ts";
import axios, { AxiosError, type AxiosRequestConfig } from "axios";
import localStorageConfig from "../configs/localStorageConfig.ts";

const useAxios = () => {
  const { acquireToken, logout } = useMsalService();

  const configureAxios = () => {
    axios.defaults.baseURL = import.meta.env.VITE_API_URL;

    axios.interceptors.request.use(
      async (config) => {
        const token = localStorage.getItem(localStorageConfig.tokenKey);

        if (token)
          config.headers.Authorization = `Bearer ${token}`;

        return config;
      },
      (error) => {
        return Promise.reject(error);
      }
    );

    axios.interceptors.response.use(
      (response) => response,
      async (error: AxiosError) => {
        const originalRequest = error.config as AxiosRequestConfig & { _retry?: boolean };

        if (error.response?.status === 401 && !originalRequest._retry) {
          originalRequest._retry = true;

          try {
            const token = await acquireToken();

            if (originalRequest.headers)
              originalRequest.headers.Authorization = `Bearer ${token}`;

            return axios(originalRequest);
          } catch (refreshError) {
            return Promise.reject(refreshError);
          }
        }

        if (originalRequest._retry)
          await logout();

        return Promise.reject(error);
      }
    );
  };

  return configureAxios;
};

export default useAxios;
