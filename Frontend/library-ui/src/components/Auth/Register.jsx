import React, { useState } from "react";
import { registerUser } from "../../api/api";
import { useNavigate } from "react-router-dom";

export default function Register() {
  const [form, setForm] = useState({
    userName: "",
    email: "",
    password: "",
    role: "Member",
  });
  const [msg, setMsg] = useState("");
  const navigate = useNavigate();

  const handleChange = (e) =>
    setForm({ ...form, [e.target.name]: e.target.value });

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await registerUser(form);
      setMsg("Registered. Please login.");
      setTimeout(() => navigate("/login"), 1200);
    } catch (err) {
      console.error(err);
      setMsg("Registration failed.");
    }
  };

  return (
    <div className="container" style={{ maxWidth: 520 }}>
      <h3 className="mt-4">Register</h3>
      {msg && <div className="alert alert-info">{msg}</div>}
      <form onSubmit={handleSubmit}>
        <div className="mb-2">
          <label>Username</label>
          <input
            name="userName"
            value={form.userName}
            onChange={handleChange}
            className="form-control"
            required
          />
        </div>
        <div className="mb-2">
          <label>Email</label>
          <input
            name="email"
            value={form.email}
            onChange={handleChange}
            className="form-control"
            required
          />
        </div>
        <div className="mb-2">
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
        <div className="mb-2">
          <label>Role</label>
          <select
            name="role"
            value={form.role}
            onChange={handleChange}
            className="form-select"
          >
            <option>Member</option>
            <option>Admin</option>
          </select>
        </div>
        <button className="btn btn-success w-100">Register</button>
      </form>
    </div>
  );
}
