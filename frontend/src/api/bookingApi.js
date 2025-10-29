import axios from 'axios';

const API_BASE = 'http://localhost:5000/api';

export const searchAvailability = async (checkin, checkout) => {
  try {
    const response = await axios.get(`${API_BASE}/rooms/availability`, {
      params: { checkin, checkout },
    });
    return response.data; // returns the real room list from backend
  } catch (error) {
    console.error("Error fetching room availability:", error);
    throw error;
  }
};

// Optional: keep other APIs
export const getBooking = (id) => axios.get(`${API_BASE}/bookings/${id}`);
export const createBooking = (data) => axios.post(`${API_BASE}/bookings`, data);
export const updateBooking = (id, data) => axios.put(`${API_BASE}/bookings/${id}`, data);
export const deleteBooking = (id) => axios.delete(`${API_BASE}/bookings/${id}`);
export const getGuestBookings = (guestId) => axios.get(`${API_BASE}/guests/${guestId}/bookings`);
