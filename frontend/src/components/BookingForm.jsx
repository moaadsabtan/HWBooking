import { useState } from 'react';

export default function BookingForm({ booking, onSave }) {
  const [formData, setFormData] = useState({
    guestId: booking.guestId,
    roomId: booking.roomId,
    checkIn: booking.checkIn,
    checkOut: booking.checkOut,
    status: booking.status
  });

  const handleChange = e => setFormData({...formData, [e.target.name]: e.target.value});
  const handleSubmit = e => {
    e.preventDefault();
    onSave(formData);
  };

  return (
    <form onSubmit={handleSubmit}>
      <label>Check-in:</label>
      <input type="date" name="checkIn" value={formData.checkIn} onChange={handleChange} />
      <label>Check-out:</label>
      <input type="date" name="checkOut" value={formData.checkOut} onChange={handleChange} />
      <label>Status:</label>
      <select name="status" value={formData.status} onChange={handleChange}>
        <option value="confirmed">Confirmed</option>
        <option value="pending">Pending</option>
        <option value="cancelled">Cancelled</option>
      </select>
      <button type="submit">Save</button>
    </form>
  );
}
