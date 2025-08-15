import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';

export default function BookingEventPage() {
  const navigate = useNavigate();
  const { id } = useParams();

  const [event, setEvent] = useState({});
  const [formData, setFormData] = useState({
    eventId: id ?? '',
    firstName: '',
    lastName: '',
    email: '',
    streetName: '',
    postalCode: '',
    city: '',
    TicketQuantity: 1, 
  });

  // Hämta eventdetaljer
  const getEvent = async () => {
    try {
      const res = await fetch(
        `https://epn-new-cqegdeg8fjc5emed.swedencentral-01.azurewebsites.net/api/Events/${id}`
      );
      if (!res.ok) {
        const text = await res.text();
        console.error('Failed to load event', res.status, text);
        return;
      }
      const json = await res.json();
     
      const data = json?.result ?? json;
      setEvent(data);
    } catch (err) {
      console.error('Error loading event', err);
    }
  };

  // Skicka bokning
  const postBooking = async () => {
    try {
      const payload = {
        ...formData,
        
        TicketQuantity: Number(formData.TicketQuantity),
      };

      const res = await fetch(
        `https://bookingservice-euchhwdpc9evgcdp.swedencentral-01.azurewebsites.net/api/bookings/`,
        {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(payload),
        }
      );

      if (!res.ok) {
        const text = await res.text();
        console.error('Booking failed!', res.status, text);
        return false;
      }

      console.log('Booking successful!');
      return true;
    } catch (err) {
      console.error('Booking failed!', err);
      return false;
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: name === 'TicketQuantity' ? Number(value) : value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const ok = await postBooking();
    if (ok) navigate('/');
  };

  
  useEffect(() => {
    setFormData((prev) => ({ ...prev, eventId: id ?? '' }));
    if (id) getEvent();
    
  }, [id]);

  return (
    <div>
      <h1>Book Event {event?.title ? `- ${event.title}` : ''}</h1>
      <div>
        <form onSubmit={handleSubmit} noValidate>
          <div>
            <label>First Name</label>
            <input
              type="text"
              name="firstName"
              value={formData.firstName}
              onChange={handleChange}
              required
            />
          </div>

          <div>
            <label>Last Name</label>
            <input
              type="text"
              name="lastName"
              value={formData.lastName}
              onChange={handleChange}
              required
            />
          </div>

          <div>
            <label>Email</label>
            <input
              type="email"
              name="email"
              value={formData.email}
              onChange={handleChange}
              required
            />
          </div>

          <div>
            <label>Street Name</label>
            <input
              type="text"
              name="streetName"
              value={formData.streetName}
              onChange={handleChange}
              required
            />
          </div>

          <div>
            <label>Postal Code</label>
            <input
              type="text"
              name="postalCode"
              value={formData.postalCode}
              onChange={handleChange}
              required
            />
          </div>

          <div>
            <label>City</label>
            <input
              type="text"
              name="city"
              value={formData.city}
              onChange={handleChange}
              required
            />
          </div>

          <div>
            <label>Tickets</label>
            <input
              type="number"
              name="TicketQuantity"
              min="1"
              value={formData.TicketQuantity}
              onChange={handleChange}
            />
          </div>

          <button type="submit">Book</button>
        </form>
      </div>
    </div>
  );
}
