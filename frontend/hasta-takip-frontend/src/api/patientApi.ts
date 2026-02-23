import api from "./axios";
import type { Patient } from "../types/patient";

export const getPatients = async (): Promise<Patient[]> => {
    const res = await api.get<Patient[]>("/patient");
    return res.data;
};

export const getPatientById = async (id: number): Promise<Patient> => {
    const res = await api.get<Patient>(`/patient/${id}`);
    return res.data;
};

export const createPatient = async (data: Omit<Patient, "id">) => {
    return api.post("/patient", data);
};

export const deletePatient = async (id: number) => {
    return api.delete(`/patient/${id}`);
};
