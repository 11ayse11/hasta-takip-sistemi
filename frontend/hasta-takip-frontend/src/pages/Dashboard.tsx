/*export default function Dashboard() {
    return (
        <div style={{ maxWidth: 600, margin: "80px auto", textAlign: "center" }}>
            <h2>Hos geldiniz</h2>

            <div style={{ marginTop: 40 }}>
                <button
                    style={{ padding: 16, marginRight: 20 }}
                    onClick={() => window.location.href = "/patients"}
                >
                     Hasta Islemleri
                </button>

                <button
                    style={{ padding: 16 }}
                    onClick={() => window.location.href = "/import"}
                >
                     Excel'den Hasta Yukle
                </button>
            </div>
        </div>
    );
}
*/
import { useNavigate } from "react-router-dom";

export default function Dashboard() {
    const navigate = useNavigate();

    return (
        <div style={{ maxWidth: 600, margin: "80px auto", textAlign: "center" }}>
            <h2>Hos geldiniz</h2>

            <div style={{ marginTop: 40 }}>
                <button
                    style={{ padding: 16, marginRight: 20 }}
                    onClick={() => navigate("/patients")}
                >
                    Hasta Islemleri
                </button>

                <button
                    style={{ padding: 16 }}
                    onClick={() => navigate("/import")}
                >
                    Excel'den Hasta Yukle
                </button>
            </div>
        </div>
    );
}
