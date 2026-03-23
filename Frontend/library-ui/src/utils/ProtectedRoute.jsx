import React from "react";
import { Navigate } from "react-router-dom";

export default function ProtectedRoute({ children, roleRequired }) {
  const token = localStorage.getItem("token");
  const userData = JSON.parse(localStorage.getItem("userData"));

  // لو مش متسجل دخول خالص
  if (!token || !userData) {
    return <Navigate to="/login" replace />;
  }

  // لو محدد role ومش متوافق مع الدور الحالي
  if (roleRequired && userData.role !== roleRequired) {
    // ممكن توجهه للصفحة الافتراضية للدور بتاعه
    const redirectPath = userData.role === "Admin" ? "/admin" : "/member";
    return <Navigate to={redirectPath} replace />;
  }

  // لو كل حاجة تمام
  return children;
}
