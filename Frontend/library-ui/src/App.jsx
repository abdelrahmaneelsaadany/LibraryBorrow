import React from "react";
import { Routes, Route } from "react-router-dom";
import Navbar from "./components/Navbar";
import Login from "./components/Auth/Login";
import Register from "./components/Auth/Register";
import BooksPage from "./pages/BooksPage";
import BorrowPage from "./pages/BorrowFormPage";
import AdminDashboard from "./pages/AdminDashboard";
import MemberDashboard from "./pages/MemberDashboard";
import MembersPage from "./pages/MembersPage";
import UpdateProfilePage from "./pages/UpdateProfilePage";

export default function App() {
  return (
    <>
      <Navbar />
      <div className="container mt-4">
        <Routes>
          <Route path="/admin-dashboard" element={<AdminDashboard />} />
          <Route path="/member-dashboard" element={<MemberDashboard />} />
          <Route path="/members" element={<MembersPage />} />
          <Route path="/update-profile" element={<UpdateProfilePage />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/books" element={<BooksPage />} />
          <Route path="/borrows" element={<BorrowPage />} />
          <Route path="/my-borrows" element={<BorrowPage />} />
          <Route path="*" element={<Login />} />
        </Routes>
      </div>
    </>
  );
}
