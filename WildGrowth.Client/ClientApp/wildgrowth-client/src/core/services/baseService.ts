import axios, { type AxiosRequestConfig, type AxiosResponse } from 'axios';

const getToken = (): string | null =>
  localStorage.getItem('token');

axios.defaults.baseURL = 'https://todo/';

axios.interceptors.request.use(
  async (config: AxiosRequestConfig) => {
    const token = getToken();

    return token
      ? config.headers = {
        ...config.headers,
        Authorization: `Bearer ${token}`
      }
      : config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

const getRequest = async <T>(url: string, config?: AxiosRequestConfig): Promise<T | void> =>
  await axios
    .get<T>(url, config)
    .then((response: AxiosResponse<T>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

const postRequest = async <T, D>(url: string, data: D, config?: AxiosRequestConfig): Promise<T | void> =>
  await axios
    .post<T>(url, data, config)
    .then((response: AxiosResponse<T>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

const putRequest = async <T, D>(url: string, data: D, config?: AxiosRequestConfig): Promise<T | void> =>
  await axios
    .put<T>(url, data, config)
    .then((response: AxiosResponse<T>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

const deleteRequest = async <T>(url: string, config?: AxiosRequestConfig): Promise<T | void> =>
  await axios
    .delete<T>(url, config)
    .then((response: AxiosResponse<T>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

export const baseService = {
  getRequest,
  postRequest,
  putRequest,
  deleteRequest
};