import api from "./axios";
import type { Patient } from "../types/patient";

export const getPatients = async (): Promise<Patient[]> => {
    const res = await api.get<Patient[]>("/patient");
    return res.data;
};
export const deletePatient = async (id: number) => {
    return api.delete(`/patient/${id}`);
};
/*export const importPatients = async (file: File) => {
    const formData = new FormData();
    formData.append("file", file);

    const res = await api.post("/patient/import", formData, {
        headers: {
            "Content-Type": "multipart/form-data",
        },
    });

    return res.data;
};*/
export const importPatients = async (file: File) => {
    const formData = new FormData();
    formData.append("file", file);

    const res = await api.post("/patient/import", formData);

    return res.data;
};