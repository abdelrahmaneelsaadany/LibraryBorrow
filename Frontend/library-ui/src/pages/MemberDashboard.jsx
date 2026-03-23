import React from "react";
import "bootstrap/dist/css/bootstrap.min.css";

export default function MemberDashboard() {
  return (
    <div className="text-center mt-5">
      <h2 className="fw-bold mb-4">📖 Member Dashboard</h2>

      <div className="row justify-content-center">
        <div className="col-md-4">
          <div className="card shadow-sm border-0 mb-4">
            <div className="card-body">
              <h5 className="card-title">Browse Books</h5>
              <p className="card-text text-muted">
                View all available books and borrow your favorites.
              </p>
              <a href="/books" className="btn btn-primary w-100">
                View Books
              </a>
            </div>
          </div>
        </div>

        <div className="col-md-4">
          <div className="card shadow-sm border-0 mb-4">
            <div className="card-body">
              <h5 className="card-title">My Borrowed Books</h5>
              <p className="card-text text-muted">
                Check your current borrows, due dates, and fines.
              </p>
              <a href="/my-borrows" className="btn btn-success w-100">
                View My Borrows
              </a>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
