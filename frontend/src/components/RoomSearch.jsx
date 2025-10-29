import { useState } from "react";
import { getAvailableRooms } from "../api/bookingApi";

export default function RoomSearch() {
  const [checkin, setCheckin] = useState("");
  const [checkout, setCheckout] = useState("");
  const [rooms, setRooms] = useState([]);
  const [loading, setLoading] = useState(false);

  const handleSearch = async () => {
    setLoading(true);
    try {
      const res = await getAvailableRooms(checkin, checkout);
      setRooms(res.data);
    } catch (err) {
      alert("Error fetching rooms");
    }
    setLoading(false);
  };

  return (
    <div>
      <h2>Search Rooms</h2>
      <input type="date" value={checkin} onChange={e => setCheckin(e.target.value)} />
      <input type="date" value={checkout} onChange={e => setCheckout(e.target.value)} />
      <button onClick={handleSearch} disabled={loading}>
        {loading ? "Searching..." : "Search"}
      </button>
      <ul>
        {rooms.map(r => (
          <li key={r.id}>{r.roomType} #{r.roomNumber}</li>
        ))}
      </ul>
    </div>
  );
}