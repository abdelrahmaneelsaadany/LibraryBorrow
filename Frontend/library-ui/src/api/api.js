const BASE_URL = "https://localhost:7152/api";

export async function apiRequest(
  path,
  method = "GET",
  body = null,
  auth = true
) {
  const token = localStorage.getItem("token");
  const headers = {
    "Content-Type": "application/json",
  };
  if (auth && token) headers["Authorization"] = `Bearer ${token}`;

  const response = await fetch(`${BASE_URL}${path}`, {
    method,
    headers,
    body: body ? JSON.stringify(body) : null,
  });

  if (!response.ok) {
    const msg = await response.text();
    throw new Error(`Error ${response.status}: ${msg}`);
  }

  return await response.json().catch(() => ({}));
}

// ✅ Auth
export async function loginUser(credentials) {
  return apiRequest("/Auth/login", "POST", credentials, false);
}

export async function registerUser(data) {
  return apiRequest("/Auth/register", "POST", data, false);
}

// ✅ Books
export async function getAllBooks() {
  return apiRequest("/Book");
}

export async function getBookById(id) {
  return apiRequest(`/Book/${id}`);
}

export async function addBook(book) {
  return apiRequest("/Book", "POST", book);
}

export async function updateBook(id, book) {
  return apiRequest(`/Book/${id}`, "PUT", book);
}

export async function deleteBook(id) {
  return apiRequest(`/Book/${id}`, "DELETE");
}

// ✅ Borrows
export async function getAllBorrows() {
  return apiRequest("/BookBorrow");
}

export async function borrowBook(data) {
  return apiRequest("/BookBorrow", "POST", data);
}

export async function returnBook(data) {
  return apiRequest("/BookBorrow/return", "PUT", data);
}

export async function getMyBorrows() {
  return apiRequest("/BookBorrow/myRecords");
}
// ✅ Members (Admin / Member)
export async function getAllMembers() {
  return apiRequest("/Member"); // Admin فقط
}

export async function getMemberById(id) {
  return apiRequest(`/Member/${id}`); // Admin أو Member بنفس الـ id
}

export async function updateMemberProfile(id, data) {
  return apiRequest(`/Member/${id}`, "PUT", data); // Member فقط
}
