// src/pages/MembersPage.jsx
import React, { useEffect, useState } from "react";
import { getAllMembers } from "../api/api";

export default function MembersPage() {
  const [members, setMembers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [selectedMember, setSelectedMember] = useState(null);

  const loadMembers = async () => {
    try {
      const data = await getAllMembers();
      setMembers(data);
    } catch (err) {
      console.error(err);
      setError("Failed to load members.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadMembers();
  }, []);

  if (loading) return <p className="text-center mt-4">Loading...</p>;
  if (error) return <p className="text-center mt-4 text-danger">{error}</p>;

  return (
    <div className="container mt-4">
      <h3>Members</h3>
      <table className="table table-striped mt-3">
        <thead className="table-dark">
          <tr>
            <th>#</th>
            <th>Username</th>
            <th>Email</th>
            <th>Fines</th>
            <th>Total Borrows</th>
            <th>Action</th>
          </tr>
        </thead>
        <tbody>
          {members.map((member, index) => (
            <tr key={member.memberId}>
              <td>{index + 1}</td>
              <td>{member.userName}</td>
              <td>{member.email}</td>
              <td>${member.fines.toFixed(2)}</td>
              <td>{member.borrowRecords.length}</td>
              <td>
                <button
                  className="btn btn-sm btn-primary"
                  onClick={() => setSelectedMember(member)}
                >
                  View Details
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {/* Modal */}
      {selectedMember && (
        <div
          className="modal show d-block"
          tabIndex="-1"
          onClick={() => setSelectedMember(null)}
        >
          <div
            className="modal-dialog modal-lg"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">
                  {selectedMember.userName} Borrow Records
                </h5>
                <button
                  type="button"
                  className="btn-close"
                  onClick={() => setSelectedMember(null)}
                ></button>
              </div>
              <div className="modal-body">
                <table className="table table-bordered">
                  <thead>
                    <tr>
                      <th>#</th>
                      <th>Book ID</th>
                      <th>Borrow Date</th>
                      <th>Due Date</th>
                      <th>Return Date</th>
                      <th>Fine</th>
                    </tr>
                  </thead>
                  <tbody>
                    {selectedMember.borrowRecords.map((record, idx) => (
                      <tr key={record.id}>
                        <td>{idx + 1}</td>
                        <td>{record.bookId}</td>
                        <td>{record.borrowDate}</td>
                        <td>{record.dueDate}</td>
                        <td>{record.returnDate || "-"}</td>
                        <td>${record.fine.toFixed(2)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
              <div className="modal-footer">
                <button
                  className="btn btn-secondary"
                  onClick={() => setSelectedMember(null)}
                >
                  Close
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
