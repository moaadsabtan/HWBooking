import { Link } from 'react-router-dom';

export default function RoomCard({ room }) {
  return (
    <div style={{ border: '1px solid gray', padding: '10px', margin: '10px' }}>
      <h3>Room {room.roomNumber} - {room.roomType}</h3>
      <p>Status: {room.status}</p>
      <Link to={`/booking/${room.id}`}>Book / Edit</Link>
    </div>
  );
}
