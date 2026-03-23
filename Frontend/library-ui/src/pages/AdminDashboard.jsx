import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";

export default function AdminDashboard() {
  return (
    <div className="text-center mt-5">
      <h2 className="fw-bold mb-4">📚 Admin Dashboard</h2>

      <div className="row justify-content-center">
        <div className="col-md-3">
          <div className="card shadow-sm border-0 mb-4">
            <div className="card-body">
              <h5 className="card-title">Manage Books</h5>
              <p className="card-text text-muted">
                Add, edit, and delete books from the library.
              </p>
              <a href="/books" className="btn btn-primary w-100">
                Go to Books
              </a>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card shadow-sm border-0 mb-4">
            <div className="card-body">
              <h5 className="card-title">View Borrow Records</h5>
              <p className="card-text text-muted">
                See all borrow transactions and manage returns.
              </p>
              <a href="/borrows" className="btn btn-success w-100">
                View Borrows
              </a>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card shadow-sm border-0 mb-4">
            <div className="card-body">
              <h5 className="card-title">Manage Members</h5>
              <p className="card-text text-muted">
                View and manage all library members.
              </p>
              <a href="/members" className="btn btn-warning w-100">
                Manage Users
              </a>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
