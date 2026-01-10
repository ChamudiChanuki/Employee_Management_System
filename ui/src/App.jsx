import { useEffect, useState } from "react";
import EmployeeForm from "./components/EmployeeForm";
import EmployeeTable from "./components/EmployeeTable";
import { createEmployee, getEmployees } from "./services/employeeService";

export default function App() {
  const [employees, setEmployees] = useState([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState("");

  // ✅ Async operation: fetch employees from API
  async function loadEmployees() {
    setPageError("");
    setLoading(true);

    try {
      const data = await getEmployees();
      setEmployees(data);
    } catch (err) {
      setPageError(err?.response?.data?.message || err.message || "Failed to load employees.");
    } finally {
      setLoading(false);
    }
  }

  async function handleCreate(payload) {
    await createEmployee(payload);
    await loadEmployees();
  }

  useEffect(() => {
    loadEmployees();
  }, []);

  return (
    <div style={{ maxWidth: 900, margin: "30px auto", padding: 16, fontFamily: "Arial" }}>
      <h1>Employee Management</h1>

      {pageError && (
        <div style={{ background: "#ffe5e5", padding: 12, borderRadius: 8, marginBottom: 12 }}>
          <b>Error:</b> {pageError}
        </div>
      )}

      <div style={{ display: "grid", gap: 16 }}>
        <EmployeeForm onCreate={handleCreate} />
        <EmployeeTable employees={employees} loading={loading} />
      </div>
    </div>
  );
}
