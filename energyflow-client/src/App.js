import React, { useEffect, useState } from "react";
import * as signalR from "@microsoft/signalr";

function App() {
  const [messages, setMessages] = useState([]);
  const [dailySummary, setDailySummary] = useState([]);

  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl("https://localhost:7026/streamingHub")
      .withAutomaticReconnect()
      .build();

    connection
      .start()
      .then(() => {
        console.log("SignalR Connected");

        connection.on("ReceiveEnergyData", (message) => {
          setMessages((prev) => [...prev, message]);
        });
      })
      .catch((err) => console.error(err));

    fetchDailySummary();
  }, []);

  const fetchDailySummary = async () => {
    try {
      const response = await fetch(
        "https://localhost:7026/api/EnergyMarket/daily-summary"
      );

      const data = await response.json();
      setDailySummary(data);
    } catch (error) {
      console.error("Daily summary error:", error);
    }
  };

  return (
    <div style={{ padding: "20px" }}>
      <h1>Energy Market Live Dashboard</h1>

      <h2>Live RabbitMQ Messages</h2>

      {messages.map((msg, index) => (
        <div
          key={index}
          style={{
            border: "1px solid gray",
            borderRadius: "8px",
            padding: "10px",
            marginBottom: "10px",
          }}
        >
          {msg}
        </div>
      ))}

      <hr />

      <h2>Daily Summary Report</h2>

      <button onClick={fetchDailySummary}>Refresh Summary</button>

      <table border="1" cellPadding="10" style={{ marginTop: "15px" }}>
        <thead>
          <tr>
            <th>Date</th>
            <th>Average Price</th>
            <th>Total Consumption</th>
            <th>Total Production</th>
            <th>Record Count</th>
          </tr>
        </thead>

        <tbody>
          {dailySummary.map((item, index) => (
            <tr key={index}>
              <td>{new Date(item.date).toLocaleDateString()}</td>
              <td>{item.averagePrice}</td>
              <td>{item.totalConsumption}</td>
              <td>{item.totalProduction}</td>
              <td>{item.recordCount}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default App;