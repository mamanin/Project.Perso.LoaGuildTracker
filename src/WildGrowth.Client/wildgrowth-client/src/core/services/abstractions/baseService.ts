import axios, { type AxiosRequestConfig, type AxiosResponse } from 'axios';

const getRequest = async <TResponse>(
  url: string,
  config?: AxiosRequestConfig,
): Promise<TResponse> =>
  await axios
    .get<TResponse>(url, config)
    .then((response: AxiosResponse<TResponse>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

const postRequest = async <TResponse, TData>(
  url: string,
  data?: TData,
  config?: AxiosRequestConfig,
): Promise<TResponse> =>
  await axios
    .post<TResponse>(url, data, config)
    .then((response: AxiosResponse<TResponse>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

const putRequest = async <TResponse, TData>(
  url: string,
  data: TData,
  config?: AxiosRequestConfig,
): Promise<TResponse> =>
  await axios
    .put<TResponse>(url, data, config)
    .then((response: AxiosResponse<TResponse>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

const deleteRequest = async <TResponse>(
  url: string,
  config?: AxiosRequestConfig,
): Promise<TResponse | undefined> =>
  await axios
    .delete<TResponse>(url, config)
    .then((response: AxiosResponse<TResponse>) => response.data)
    .catch((err: Error) => {
      throw err;
    });

export const baseService = {
  deleteRequest,
  getRequest,
  postRequest,
  putRequest,
};
