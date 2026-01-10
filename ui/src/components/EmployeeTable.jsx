export default function EmployeeTable({ employees, loading }) {
  return (
    <div className="card">
      <h2 style={{ marginTop: 0, marginBottom: 12, fontSize: 28, fontWeight: 900 }}>Employees</h2>

      {loading ? (
        <p style={{ color: "#9ca3af" }}>Loading...</p>
      ) : employees.length === 0 ? (
        <p style={{ color: "#9ca3af" }}>No employees found.</p>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Full Name</th>
              <th>Email</th>
              <th>Role</th>
              <th>Department</th>
              <th>Created</th>
            </tr>
          </thead>

          <tbody>
            {employees.map((e) => (
              <tr key={e.id}>
                <td>{e.fullName}</td>
                <td>{e.email}</td>
                <td>{e.role}</td>
                <td>{e.department}</td>
                <td>{new Date(e.createdAtUtc).toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}
