export default function EmployeeTable({ employees, loading }) {
  return (
    <div style={{ border: "1px solid #ddd", padding: 16, borderRadius: 8 }}>
      <h2 style={{ marginTop: 0 }}>Employees</h2>

      {loading ? (
        <p>Loading...</p>
      ) : employees.length === 0 ? (
        <p>No employees found.</p>
      ) : (
        <table width="100%" cellPadding="8" style={{ borderCollapse: "collapse" }}>
          <thead>
            <tr style={{ background: "#f5f5f5" }}>
              <th align="left">Full Name</th>
              <th align="left">Email</th>
              <th align="left">Role</th>
              <th align="left">Department</th>
              <th align="left">Created</th>
            </tr>
          </thead>

          <tbody>
            {employees.map((e) => (
              <tr key={e.id} style={{ borderTop: "1px solid #eee" }}>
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
