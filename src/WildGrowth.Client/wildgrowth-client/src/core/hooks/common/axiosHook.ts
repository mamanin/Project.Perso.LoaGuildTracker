import constantsConfig from "@/core/configs/constantsConfig.ts";
import useMsalService from "@/core/hooks/common/msalServiceHook.ts";
import axios, { AxiosError, type AxiosRequestConfig } from "axios";
import { useEffect } from "react";

const useAxios = () => {
  const { acquireToken, logout } = useMsalService();

  useEffect(() => {
    axios.defaults.baseURL = import.meta.env.VITE_API_URL;

    axios.interceptors.request.use(
      async (config) => {
        const token = localStorage.getItem(constantsConfig.localStorage.tokenKey);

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

            console.log("token refreshed", token);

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
  }, [acquireToken, logout]);
};

export default useAxios;
