import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { getBooking, updateBooking } from '../api/bookingApi';
import BookingForm from '../components/BookingForm';

export default function BookingPage() {
  const { id } = useParams();
  const [booking, setBooking] = useState(null);

  useEffect(() => {
    getBooking(id).then(data => setBooking(data));
  }, [id]);

  const handleSave = async (updatedBooking) => {
    await updateBooking(id, updatedBooking);
    alert('Booking updated!');
  };

  if (!booking) return <p>Loading...</p>;

  return (
    <div className="container">
      <h1>Edit Booking #{id}</h1>
      <BookingForm booking={booking} onSave={handleSave} />
    </div>
  );
}
