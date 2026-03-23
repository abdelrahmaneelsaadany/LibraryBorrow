import React, { useEffect, useState } from "react";
import {
  getAllBooks,
  borrowBook,
  addBook,
  updateBook,
  deleteBook,
} from "../api/api";
import { jwtDecode } from "jwt-decode";

export default function BooksPage() {
  const [books, setBooks] = useState([]);
  const [message, setMessage] = useState("");
  const [editingBook, setEditingBook] = useState(null);
  const [formData, setFormData] = useState({
    title: "",
    author: "",
    isAvailable: true,
  });
  const [newBook, setNewBook] = useState({
    title: "",
    author: "",
    isAvailable: true,
  });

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
      const data = await getAllBooks();
      setBooks(data);
    } catch (err) {
      console.error(err);
      setMessage("Failed to load books.");
    }
  };

  useEffect(() => {
    load();
  }, []);

  // Borrow book (for Members)
  const handleBorrow = async (bookId) => {
    try {
      const borrowDate = new Date().toISOString();
      const due = new Date();
      due.setDate(due.getDate() + 7);
      await borrowBook({ bookId, borrowDate, dueDate: due.toISOString() });
      setMessage("Borrow successful");
      load();
    } catch (err) {
      console.error(err);
      setMessage("Failed to borrow");
    }
  };

  // Delete book (for Admin)
  const handleDelete = async (bookId) => {
    if (!window.confirm("Are you sure you want to delete this book?")) return;
    try {
      await deleteBook(bookId);
      setMessage("Book deleted successfully");
      load();
    } catch (err) {
      console.error(err);
      setMessage("Failed to delete book");
    }
  };

  // Edit book
  const startEdit = (book) => {
    setEditingBook(book.id);
    setFormData({
      title: book.title,
      author: book.author,
      isAvailable: book.isAvailable,
    });
  };

  const cancelEdit = () => {
    setEditingBook(null);
    setFormData({ title: "", author: "", isAvailable: true });
  };

  const saveEdit = async () => {
    try {
      await updateBook(editingBook, formData);
      setMessage("Book updated successfully!");
      setEditingBook(null);
      load();
    } catch (err) {
      console.error(err);
      setMessage("Failed to update book.");
    }
  };

  // Add book (Admin)
  const handleAddBook = async (e) => {
    e.preventDefault();
    try {
      const added = await addBook(newBook);
      setMessage("Book added successfully!");
      setBooks([...books, added]); // اعرضه فوراً بدون reload
      setNewBook({ title: "", author: "", isAvailable: true });
    } catch (err) {
      console.error(err);
      setMessage("Failed to add book.");
    }
  };

  return (
    <>
      <h3 className="mb-3">Books</h3>
      {message && <div className="alert alert-info">{message}</div>}

      <div className="d-flex gap-3" style={{ width: "100%" }}>
        {/* Form */}
        {role === "Admin" && (
          <form
            className="p-3 border rounded flex-shrink-0"
            style={{ width: "300px" }}
            onSubmit={handleAddBook}
          >
            <h5>Add New Book</h5>
            <div className="mb-3">
              <label>Title</label>
              <input
                type="text"
                className="form-control"
                value={newBook.title}
                onChange={(e) =>
                  setNewBook({ ...newBook, title: e.target.value })
                }
                required
              />
            </div>
            <div className="mb-3">
              <label>Author</label>
              <input
                type="text"
                className="form-control"
                value={newBook.author}
                onChange={(e) =>
                  setNewBook({ ...newBook, author: e.target.value })
                }
                required
              />
            </div>
            <div className="mb-3">
              <label>Available</label>
              <select
                className="form-select"
                value={newBook.isAvailable}
                onChange={(e) =>
                  setNewBook({
                    ...newBook,
                    isAvailable: e.target.value === "true",
                  })
                }
              >
                <option value="true">Yes</option>
                <option value="false">No</option>
              </select>
            </div>
            <button className="btn btn-primary">Add Book</button>
          </form>
        )}

        {/* Table */}
        <div className="flex-grow-1">
          <table className="table table-bordered align-middle">
            <thead className="table-dark">
              <tr>
                <th>ID</th>
                <th>Title</th>
                <th>Author</th>
                <th>Available</th>
                <th>Action</th>
              </tr>
            </thead>
            <tbody>
              {books.map((b) => (
                <tr key={b.id}>
                  <td>{b.id}</td>
                  <td>
                    {editingBook === b.id ? (
                      <input
                        type="text"
                        className="form-control"
                        value={formData.title}
                        onChange={(e) =>
                          setFormData({ ...formData, title: e.target.value })
                        }
                      />
                    ) : (
                      b.title
                    )}
                  </td>
                  <td>
                    {editingBook === b.id ? (
                      <input
                        type="text"
                        className="form-control"
                        value={formData.author}
                        onChange={(e) =>
                          setFormData({ ...formData, author: e.target.value })
                        }
                      />
                    ) : (
                      b.author
                    )}
                  </td>
                  <td>
                    {editingBook === b.id ? (
                      <select
                        className="form-select"
                        value={formData.isAvailable}
                        onChange={(e) =>
                          setFormData({
                            ...formData,
                            isAvailable: e.target.value === "true",
                          })
                        }
                      >
                        <option value="true">Yes</option>
                        <option value="false">No</option>
                      </select>
                    ) : b.isAvailable ? (
                      "Yes"
                    ) : (
                      "No"
                    )}
                  </td>
                  <td>
                    {role === "Member" && b.isAvailable && (
                      <button
                        className="btn btn-sm btn-primary me-2"
                        onClick={() => handleBorrow(b.id)}
                      >
                        Borrow
                      </button>
                    )}
                    {role === "Admin" && (
                      <>
                        {editingBook === b.id ? (
                          <>
                            <button
                              className="btn btn-sm btn-success me-2"
                              onClick={saveEdit}
                            >
                              Save
                            </button>
                            <button
                              className="btn btn-sm btn-secondary"
                              onClick={cancelEdit}
                            >
                              Cancel
                            </button>
                          </>
                        ) : (
                          <>
                            <button
                              className="btn btn-sm btn-warning me-2"
                              onClick={() => startEdit(b)}
                            >
                              Edit
                            </button>
                            <button
                              className="btn btn-sm btn-danger"
                              onClick={() => handleDelete(b.id)}
                            >
                              Delete
                            </button>
                          </>
                        )}
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </>
  );
}
