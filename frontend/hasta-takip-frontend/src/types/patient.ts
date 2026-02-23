export interface Patient {
    id: number;
    firstName: string;
    lastName: string;
    tcKimlikNo: string;
    diseases?: string;
    lastVisitDate?: string;
    nextVisitDate?: string;
    doctorNotes?: string;
}
