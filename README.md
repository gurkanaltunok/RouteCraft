# 🌍 RouteCraft

![RouteCraft Landing Page](src/pictures/routecraft-landing.jpg)

**RouteCraft** is an advanced web application designed to help users discover, create, and share custom travel routes. This project was developed as a graduation project for the Computer Engineering Department at **Girne American University (GAU)**.

## 🎓 Project Team
- **Oğuz Gürkan ALTUNOK**
- **Ali Can ALTUN**
- **Özgür EVECEN**
- **Supervisor:** Elvin BACI

---

## ✨ Features

- **🗺️ Interactive Maps & Routing:** Discover places and create complex routes seamlessly using Mapbox and Google Places API.
- **🌤️ Real-Time Weather Integration:** Check the weather conditions on your customized routes via OpenWeatherMap API.
- **🛡️ AI-Powered Content Moderation:** Automatically filters toxic comments and profanity using HuggingFace's `toxic-bert` model to ensure a safe community environment.
- **👥 Group Management:** Create groups, invite friends, and plan trips together collaboratively.
- **📊 Admin Dashboard:** Comprehensive admin panel to manage users, routes, content moderation, and site statistics.
- **✉️ Email Notifications:** Automated emails for user registration, group invites, and important updates via SMTP.

---

## 📸 Screenshots

### Home & Discovery
<div align="center">
  <img src="src/pictures/routecraft-home.jpg" width="49%" alt="Home Page" />
  <img src="src/pictures/routecraft-discover.jpg" width="49%" alt="Discover Routes" />
</div>

### Route Management
<div align="center">
  <img src="src/pictures/routecraft-routes-list.jpg" width="49%" alt="Routes List" />
  <img src="src/pictures/routecraft-route-create.png" width="49%" alt="Create Route" />
</div>

### Route Detail & Groups
<div align="center">
  <img src="src/pictures/routecraft-route-detail.jpg" width="49%" alt="Route Detail" />
  <img src="src/pictures/routecraft-groups.jpg" width="49%" alt="Groups" />
</div>

### Admin Dashboard
<div align="center">
  <img src="src/pictures/routecraft-admin.png" width="80%" alt="Admin Dashboard" />
</div>

---

## 🛠️ Technology Stack

### Backend
- **C# / ASP.NET Core**
- **Clean Architecture Pattern** (API, Application, Domain, Infrastructure layers)
- **Entity Framework Core & SQL Server**
- **JWT Authentication**

### Frontend
- **React.js & Next.js** (App Router)
- **Tailwind CSS** (for styling)

### External APIs & Integrations
- **Mapbox API** (Maps & Routing)
- **Google Places API** (Location Data)
- **OpenWeatherMap API** (Weather Information)
- **HuggingFace Inference API** (`unitary/toxic-bert` for toxicity analysis)

---

## 📄 License

This project is proprietary and closed-source. 

**Copyright (c) 2026 Oğuz Gürkan ALTUNOK, Ali Can ALTUN, Özgür EVECEN.**

All Rights Reserved. You may not copy, reproduce, distribute, publish, display, perform, modify, create derivative works, transmit, or in any way exploit any such content without explicit permission from the authors. See the [LICENSE](LICENSE) file for more information.
