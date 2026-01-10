import axios from "axios";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export async function getEmployees() {
  const res = await axios.get(`${API_BASE_URL}/api/employees`);
  return res.data;
}

export async function createEmployee(payload) {
  const res = await axios.post(`${API_BASE_URL}/api/employees`, payload, {
    headers: { "Content-Type": "application/json" },
  });
  return res.data;
}
