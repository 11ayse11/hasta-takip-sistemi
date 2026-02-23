import { useState } from "react";
import { login } from "../api/auth";

export default function Login() {
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();

        try {
            const res = await login({ username, password });
            console.log("TOKEN GELDÝ:", res.token);
            localStorage.setItem("token", res.token);
            //window.location.href = "/patients";
            window.location.href = "/dashboard";
        } catch {
            setError("Kullanici adi veya sifre hatali");
        }
    };

    return (
        <div style={{ maxWidth: 400, margin: "100px auto" }}>
            <h2>Giris Yap</h2>

            <form onSubmit={handleSubmit}>
                <input
                    placeholder="Kullanici Adi"
                    value={username}
                    onChange={(e) => setUsername(e.target.value)}
                />

                <input
                    type="password"
                    placeholder="Sifre"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                />

                <button type="submit">Giris</button>
            </form>

            {error && <p style={{ color: "red" }}>{error}</p>}
        </div>
    );
}
