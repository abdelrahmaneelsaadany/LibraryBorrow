import React, { useEffect, useState, useCallback } from "react";
import { getMemberById, updateMemberProfile } from "../api/api";

export default function UpdateProfilePage() {
  const [form, setForm] = useState({ userName: "", email: "" });
  const [msg, setMsg] = useState("");

  // ناخد memberId الرقمي من userData
  const userData = JSON.parse(localStorage.getItem("userData"));
  const memberId = userData?.id; // ده لازم يكون رقم

  const loadProfile = useCallback(async () => {
    if (!memberId) return;
    try {
      const data = await getMemberById(memberId); // memberId الرقمي
      setForm({ userName: data.userName, email: data.email });
    } catch (err) {
      console.error(err);
      setMsg("Failed to load profile.");
    }
  }, [memberId]);

  useEffect(() => {
    loadProfile();
  }, [loadProfile]);

  const handleChange = (e) =>
    setForm({ ...form, [e.target.name]: e.target.value });

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!memberId) return;
    try {
      const updated = await updateMemberProfile(memberId, form);
      setMsg("Profile updated successfully!");
      localStorage.setItem(
        "userData",
        JSON.stringify({
          ...userData,
          userName: updated.userName,
          email: updated.email,
        })
      );
    } catch (err) {
      console.error(err);
      setMsg("Failed to update profile.");
    }
  };

  return (
    <div className="container" style={{ maxWidth: 500 }}>
      <h3 className="mt-4">Update Profile</h3>
      {msg && <div className="alert alert-info">{msg}</div>}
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
          <label>Email</label>
          <input
            name="email"
            value={form.email}
            onChange={handleChange}
            className="form-control"
            type="email"
            required
          />
        </div>
        <button className="btn btn-primary">Update</button>
      </form>
    </div>
  );
}
