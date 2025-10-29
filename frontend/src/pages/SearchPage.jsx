import { useState } from 'react';
import { searchAvailability } from '../api/bookingApi';
import RoomCard from '../components/RoomCard';

export default function SearchPage() {
  const [checkin, setCheckin] = useState('');
  const [checkout, setCheckout] = useState('');
  const [rooms, setRooms] = useState([]);
  const [loading, setLoading] = useState(false);

  const handleSearch = async () => {
    setLoading(true);
    const result = await searchAvailability(checkin, checkout);
    setRooms(result);
    setLoading(false);
  };

  return (
    <div className="container">
      <h1>Search Rooms</h1>
      <input type="date" value={checkin} onChange={e => setCheckin(e.target.value)} />
      <input type="date" value={checkout} onChange={e => setCheckout(e.target.value)} />
      <button onClick={handleSearch}>Search</button>
      {loading ? <p>Loading...</p> : null}
      <div>
        {rooms.map(room => (
          <RoomCard key={room.id} room={room} />
        ))}
      </div>
    </div>
  );
}
