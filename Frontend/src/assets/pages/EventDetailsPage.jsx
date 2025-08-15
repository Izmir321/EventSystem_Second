import React, { useEffect, useState } from 'react';
import '../../App.css'; // rätt väg till App.css
import { useParams } from 'react-router-dom';


const EventDetailsPage = () => {
  const {id} = useParams()

 const [event, setEvent] = useState({})
 
  const getEvents = async () => {
        const res = await fetch(`https://epn-new-cqegdeg8fjc5emed.swedencentral-01.azurewebsites.net/api/Events${id}`)

    if (res.ok) {
      const response = await res.json()
      SetEvent(response.result)
    }
  }

      useEffect(() => {
          getEvents()
      }, [])

  return (
    <div className="event-details">
              <h1>{event.title}</h1>
              <Link to={`events/booking/${id}`}>Book Event</Link>
    </div>
  )
}

export default EventDetailsPage

