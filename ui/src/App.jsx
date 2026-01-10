import { useEffect, useState } from "react";
import EmployeeForm from "./components/EmployeeForm";
import EmployeeTable from "./components/EmployeeTable";
import Modal from "./components/Modal";
import { createEmployee, getEmployees } from "./services/employeeService";

export default function App() {
  const [employees, setEmployees] = useState([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState("");
  const [openForm, setOpenForm] = useState(false);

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
    setOpenForm(false);
  }

  useEffect(() => {
    loadEmployees();
  }, []);

  useEffect(() => {
    document.body.style.overflow = openForm ? "hidden" : "auto";
    return () => (document.body.style.overflow = "auto");
  }, [openForm]);

  return (
    <div className="page">
      <div className="container">
        <div className="headerRow">
          <div>
            <h1 className="title">Employee Management</h1>
        
          </div>

          <button className="primaryBtn" onClick={() => setOpenForm(true)}>
            + Add Employee
          </button>
        </div>

        {pageError && (
          <div className="badgeError">
            <b>Error:</b> {pageError}
          </div>
        )}

        
        <div className="centerRow">
          <div style={{ width: "100%", maxWidth: 980 }}>
            <EmployeeTable employees={employees} loading={loading} />
          </div>
        </div>

        <Modal title="Add Employee" open={openForm} onClose={() => setOpenForm(false)}>
          <EmployeeForm onCreate={handleCreate} />
        </Modal>
      </div>
    </div>
  );
}
