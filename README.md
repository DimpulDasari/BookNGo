## 🎬 **BookNGo – Online Movie Ticket Booking System**

**BookNGo** is a web-based movie ticket booking application built using **ASP.NET MVC** and **SQL Server**.
It allows users to browse movies, view showtimes, select seats, make payments, and manage bookings — all through an elegant, responsive interface.

---

### 🧩 **Tech Stack**

* **Frontend:** ASP.NET MVC (Razor), HTML5, CSS3
* **Backend:** C# (.NET Framework 4.7.2)
* **Database:** Microsoft SQL Server (LocalDB)
* **ORM:** Entity Framework 6
* **Architecture:** MVC (Model–View–Controller)

---

### 🚀 **Features**

#### 👥 User Management

* Sign Up / Login / Logout
* Delete Account option
* Session-based authentication

#### 🎬 Movie Module

* Dynamic movie list with poster, genre, and description
* Random 4 movies displayed on the home page
* Movie details with showtimes and pricing

#### 🎟️ Booking System

* Interactive seat selection layout (available, selected, booked states)
* Prevents double booking of seats
* Real-time seat availability update

#### 💳 Payment Module

* Debit Card payment option with basic validation
* “Pay at Counter” option for offline payment
* Payment and booking confirmation stored in DB

#### 💬 Contact & Info

* “Find Us” page for location info
* “Contact Us” form saves user messages to the database

---

### 🧱 **Database Structure**

| Table            | Purpose                                                                  |
| ---------------- | ------------------------------------------------------------------------ |
| **Users**        | Stores registered user details                                           |
| **Movies**       | Contains movie info (title, genre, language, poster, description, price) |
| **Showtimes**    | Holds showtime details and seat availability                             |
| **Bookings**     | Stores user bookings and seat info                                       |
| **Payments**     | Records payment details                                                  |
| **CardPayments** | Stores masked debit card details                                         |
| **ContactUs**    | Stores user contact messages                                             |

---

### 💡 **How It Works**

1. User registers or logs in.
2. Browses available movies or selects one from the homepage.
3. Chooses a showtime and selects seats.
4. Proceeds to payment — via debit card or pay-at-counter.
5. System confirms booking and updates seat availability.
6. User can view all bookings from the *My Bookings* page.

---

### 🖼️ **Screenshots**

Add your screenshots here to showcase the UI. You can upload them to GitHub and use the image URLs directly.

| Page               | Preview                                    |
| ------------------ | ------------------------------------------ |
| **Home Page**      | ![Home Page](assets/homepage.png)          |
| **Movies Page**    | ![Movies Page](assets/movies.png)          |
| **Seat Selection** | ![Seat Selection](assets/select-seats.png) |
| **Payment Page**   | ![Payment Page](assets/payment.png)        |
| **My Bookings**    | ![My Bookings](assets/my-bookings.png)     |

---

### ⚙️ **Setup Instructions**

1. Clone this repository:

   ```bash
   git clone https://github.com/yourusername/BookNGo.git
   ```
2. Open the project in **Visual Studio**.
3. Open the **Package Manager Console** and run:

   ```bash
   Update-Database
   ```

   *(Make sure your LocalDB connection string in `Web.config` is correct.)*
4. Run the project using IIS Express.
5. You’re ready to explore **BookNGo**!

---

### 🔮 **Future Enhancements**

* Admin panel for adding movies, showtimes, and reports
* QR code–based e-tickets for users
* Email/SMS booking confirmations
* Razor Pages or React front-end integration
* Online payment gateway support (Razorpay, Paytm, etc.)

---

### 📄 **License**

This project is developed for educational purposes.
You are free to use and modify it with proper credits.

---

### 👨‍💻 **Author**

**Devicharan Dasari**
Project: *BookNGo – Online Movie Ticket Booking System*
Framework: *ASP.NET MVC with SQL Server*

---
