import BookingEventPage from './assets/pages/BookingEventPage.jsx';

import { Route, Routes } from 'react-router-dom'
import './App.css'
import EventDetailsPage from './assets/pages/EventDetailsPage'


function App() {


  return (
    <>
        <Routes>
          <Route path="/" element={<EventPage/>} />
          <Route path="/events/:id" element={<EventDetailsPage/>} />
          <Route path="/events/booking/:id" element={<BookingEventPage/>} />
        </Routes>
    </>
  )
}

export default App
