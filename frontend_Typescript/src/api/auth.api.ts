import api from "./axios";
import type { LoginRequest, LoginResponse } from "../types/authType";

export const login = async (request: LoginRequest): Promise<LoginResponse> => {
    const {data} = await api.post<LoginResponse>("/auth/login", request);
    return data;
};