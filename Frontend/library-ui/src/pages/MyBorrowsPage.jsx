import React, { useEffect, useState } from "react";
import { apiRequest } from "../api";

export default function MyBorrows() {
  const [records, setRecords] = useState([]);

  useEffect(() => {
    const fetchRecords = async () => {
      try {
        const data = await apiRequest("/bookborrow/myrecords", "GET");
        setRecords(data);
      } catch (error) {
        console.error("Error fetching records:", error);
      }
    };
    fetchRecords();
  }, []);

  return (
    <div className="container mt-5">
      <h2 className="text-center mb-4">My Borrow Records</h2>
      <table className="table table-striped table-bordered text-center">
        <thead className="table-dark">
          <tr>
            <th>ID</th>
            <th>Book ID</th>
            <th>Borrow Date</th>
            <th>Due Date</th>
            <th>Return Date</th>
            <th>Fine</th> {/* 👈 العمود الجديد */}
          </tr>
        </thead>
        <tbody>
          {records.length > 0 ? (
            records.map((record) => (
              <tr key={record.id}>
                <td>{record.id}</td>
                <td>{record.bookId}</td>
                <td>{new Date(record.borrowDate).toLocaleString()}</td>
                <td>{new Date(record.dueDate).toLocaleString()}</td>
                <td>
                  {record.returnDate
                    ? new Date(record.returnDate).toLocaleString()
                    : "Not Returned"}
                </td>
                <td>
                  {record.fine && record.fine > 0 ? (
                    <span className="text-danger fw-bold">
                      ${record.fine.toFixed(2)}
                    </span>
                  ) : (
                    <span className="text-success">No Fine</span>
                  )}
                </td>
              </tr>
            ))
          ) : (
            <tr>
              <td colSpan="6" className="text-muted">
                No borrow records found.
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
}
