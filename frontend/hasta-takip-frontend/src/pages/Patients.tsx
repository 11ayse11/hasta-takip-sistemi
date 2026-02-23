/*import { useEffect, useState } from "react";
import { getPatients } from "../api/patients";
import type { Patient } from "../types/patient";

export default function Patients() {
    const [patients, setPatients] = useState<Patient[]>([]);

    useEffect(() => {
        getPatients().then(setPatients);
    }, []);

    return (
        <div>
            <h2>Hasta Listesi</h2>

            <ul>
                {patients.map((p) => (
                    <li key={p.id}>
                        {p.firstName} {p.lastName} - {p.tcKimlikNo}
                    </li>
                ))}
            </ul>
        </div>
    );
}
*/
import { useEffect, useState } from "react";
import { getPatients, deletePatient } from "../api/patients";
import type { Patient } from "../types/patient";

type Role = "Admin" | "Doctor" | "User";

function getUserRole(): Role {
    const token = localStorage.getItem("token");
    if (!token) return "User";

    const payload = JSON.parse(atob(token.split(".")[1]));
    return payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
}

export default function Patients() {
    const [patients, setPatients] = useState<Patient[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const role = getUserRole();

    useEffect(() => {
        loadPatients();
    }, []);

    const loadPatients = async () => {
        try {
            setLoading(true);
            const data = await getPatients();
            setPatients(data);
        } catch {
            setError("Hastalar yuklenemedi");
        } finally {
            setLoading(false);
        }
    };

    const handleDelete = async (id: number) => {
        if (!confirm("Bu hastayi silmek istiyor musunuz?")) return;

        await deletePatient(id);
        setPatients((prev) => prev.filter((p) => p.id !== id));
    };

    if (loading) return <p>Yukleniyor...</p>;
    if (error) return <p style={{ color: "red" }}>{error}</p>;

    return (
        <div style={{ padding: 20 }}>
            <h2>Hasta Listesi</h2>

            <table border={1} cellPadding={8} cellSpacing={0} width="100%">
                <thead>
                    <tr>
                        <th>Ad</th>
                        <th>Soyad</th>
                        <th>TC</th>
                        <th>Hastalik</th>
                        <th>Son Ziyaret</th>
                        <th>Sonraki Ziyaret</th>
                        <th>Islemler</th>
                    </tr>
                </thead>

                <tbody>
                    {patients.map((p) => (
                        <tr key={p.id}>
                            <td>{p.firstName}</td>
                            <td>{p.lastName}</td>
                            <td>{p.tcKimlikNo}</td>
                            <td>{p.diseases ?? "-"}</td>
                            <td>{p.lastVisitDate ?? "-"}</td>
                            <td>{p.nextVisitDate ?? "-"}</td>
                            <td>
                                {(role === "Admin" || role === "Doctor") && (
                                    <button>Guncelle</button>
                                )}

                                {role === "Admin" && (
                                    <button
                                        style={{ marginLeft: 8, color: "red" }}
                                        onClick={() => handleDelete(p.id)}
                                    >
                                        Sil
                                    </button>
                                )}
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}
