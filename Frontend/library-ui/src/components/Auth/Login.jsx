import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { loginUser } from "../../api/api";
import { jwtDecode } from "jwt-decode";

export default function Login() {
  const [form, setForm] = useState({ userName: "", password: "" });
  const [err, setErr] = useState("");
  const navigate = useNavigate();

  const handleChange = (e) =>
    setForm({ ...form, [e.target.name]: e.target.value });

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const res = await loginUser(form); // expects { token }
      const token = res.token || res;
      localStorage.setItem("token", token);

      // decode token
      const decoded = jwtDecode(token);

      const memberId =
        decoded.memberId || decoded.MemberId || decoded.memberid || 0;

      const role =
        decoded.role ||
        decoded[
          "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
        ] ||
        (res.roles && res.roles[0]);

      const userName = decoded.unique_name || decoded.sub || form.userName;

      localStorage.setItem(
        "userData",
        JSON.stringify({ id: memberId, role, userName })
      );

      // redirect based on role
      if (role === "Admin") navigate("/admin-dashboard");
      else if (role === "Member") navigate("/member-dashboard");
      else navigate("/login"); // fallback
    } catch (err) {
      console.error(err);
      setErr("Invalid credentials or server error.");
    }
  };

  return (
    <div className="container" style={{ maxWidth: 420 }}>
      <h3 className="text-center mt-5">Login</h3>
      {err && <div className="alert alert-danger">{err}</div>}
      <form onSubmit={handleSubmit}>
        <div className="mb-3">
          <label>Username</label>
          <input
            name="userName"
            value={form.userName}
            onChange={handleChange}
            className="form-control"
            required
          />
        </div>
        <div className="mb-3">
          <label>Password</label>
          <input
            type="password"
            name="password"
            value={form.password}
            onChange={handleChange}
            className="form-control"
            required
          />
        </div>
        <button type="submit" className="btn btn-primary w-100">
          Login
        </button>
      </form>
    </div>
  );
}
