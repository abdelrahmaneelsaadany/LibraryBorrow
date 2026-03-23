import React, { useEffect, useState } from "react";
import { getAllBorrows, getMyBorrows, returnBook } from "../api/api";
import { jwtDecode } from "jwt-decode";

export default function BorrowPage() {
  const [borrows, setBorrows] = useState([]);
  const [message, setMessage] = useState("");

  const token = localStorage.getItem("token");
  let role = null;

  if (token) {
    try {
      const decoded = jwtDecode(token);
      role = decoded.role || decoded["role"];
    } catch {}
  }

  const load = async () => {
    try {
      const data =
        role === "Admin" ? await getAllBorrows() : await getMyBorrows();
      setBorrows(data);
    } catch {
      setMessage("Failed to load borrows");
    }
  };

  useEffect(() => {
    load();
  }, []);

  const handleReturn = async (bookId) => {
    await returnBook({ bookId });
    load();
  };

  return (
    <div className="container">
      <h3>{role === "Admin" ? "All Borrows" : "My Borrows"}</h3>
      {message && <div className="alert alert-info">{message}</div>}

      <table className="table table-bordered">
        <thead className="table-dark">
          <tr>
            <th>ID</th>
            <th>Book ID</th>
            <th>Member ID</th>
            <th>Borrow Date</th>
            <th>Due Date</th>
            <th>Returned</th>
            {role === "Member" && <th>Action</th>}
          </tr>
        </thead>
        <tbody>
          {borrows.map((r) => (
            <tr key={r.id}>
              <td>{r.id}</td>
              <td>{r.bookId}</td>
              <td>{r.memberId}</td>
              <td>{r.borrowDate}</td>
              <td>{r.dueDate}</td>
              <td>{r.returnDate ? "Yes" : "No"}</td>
              {role === "Member" && !r.returnDate && (
                <td>
                  <button
                    className="btn btn-sm btn-success"
                    onClick={() => handleReturn(r.bookId)}
                  >
                    Return
                  </button>
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
