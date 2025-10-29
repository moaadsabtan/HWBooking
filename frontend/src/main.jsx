import React from 'react';
import ReactDOM from 'react-dom/client';
import { BrowserRouter, Routes, Route } from 'react-router-dom';

import SearchPage from "./pages/SearchPage";
import BookingPage from "./pages/BookingPage";
import GuestPage from "./pages/GuestPage";

ReactDOM.createRoot(document.getElementById('root')).render(
  <BrowserRouter>
    <Routes>
      <Route path='/search' element={<SearchPage />} />
      <Route path='/booking/:id' element={<BookingPage />} />
      <Route path='/guest/:id' element={<GuestPage />} />
    </Routes>
  </BrowserRouter>
);
