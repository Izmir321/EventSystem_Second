import React from 'react'
import Header from './componenets/Header'
import Nav from './componenets/Nav'
import Footer from './componenets/Footer'
import EventList from './componenets/EventList'

const EventPage = () => {
  return (

    <div className="portal-wrapper">
      <nav />
      <header />
      <main>
        <EventList />
      </main>
      <Footer />
      
    </div>

  )
}

export default EventPage