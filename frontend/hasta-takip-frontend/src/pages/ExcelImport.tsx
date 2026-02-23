import { useState } from "react";
import { importPatients } from "../api/patients";

export default function ExcelImport() {
    const [file, setFile] = useState<File | null>(null);
    const [result, setResult] = useState<any>(null);
    const [error, setError] = useState("");

    const handleUpload = async () => {
        if (!file) return;

        try {
            const res = await importPatients(file);
            setResult(res);
            setError("");
        } catch {
            setError("Yukleme sirasinda hata olustu");
        }
    };

    return (
        <div style={{ padding: 20 }}>
            <h2>Excel ile Hasta Yukle</h2>

            <input
                type="file"
                accept=".xlsx"
                onChange={(e) => {
                    if (e.target.files)
                        setFile(e.target.files[0]);
                }}
            />

            <button onClick={handleUpload}>Yukle</button>

            {error && <p style={{ color: "red" }}>{error}</p>}

            {result && (
                <div style={{ marginTop: 20 }}>
                    <p>Toplam Satýr: {result.totalRows}</p>
                    <p>Eklenen: {result.inserted}</p>
                    <p>Atlanan: {result.skipped}</p>
                </div>
            )}
        </div>
    );
}