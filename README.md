
# Desi Zaika – Pakistani Restaurant Ordering and Billing System

## Project Overview

Desi Zaika is a Windows Forms desktop application designed
to manage restaurant menus, customer orders, billing and
order history.

The name "Desi Zaika" means traditional South Asian taste
or flavour, reflecting Pakistani cuisine and culture.

## Team Information

- Team: T21
- Team Leader: Ilsa Rehmat Bediya (S2)
- Team Member: Manal Fayyaz (S1)
- Course: Application Development 1 (420-331-VA)
- Instructor: Syed Naseem Afzal
- Vanier College – Fall 2026

## Main Features

1. Display food menu.
2. Add food items.
3. Update food items.
4. Delete food items.
5. Search and filter food items.
6. Create customer orders.
7. Update order quantities and remove items.
8. Calculate subtotals.
9. Calculate GST (5%), QST (9.975%) and final total.
10. Generate customer receipts.
11. Save customer orders.
12. View order history.

## Additional Features

- English, French, Spanish and Urdu language support.
- Right-to-left text support for Urdu.
- Automatic bill recalculation.
- Input validation and error handling.
- Database transactions.
- Prevention of order modifications after saving.
- Pakistani-inspired green and gold interface.

## Technologies Used

- C#
- Windows Forms
- .NET 10
- Visual Studio 2026
- Microsoft SQL Server LocalDB
- Git and GitHub

## Application Forms

- MainForm
- MenuManagementForm
- AddFoodForm
- BillingForm
- OrderHistoryForm

## Database

Database Name: DesiZaikaDB

The database contains three tables:

- FoodItems
- Orders
- OrderItems

Orders and OrderItems have a one-to-many relationship
through OrderID.

## Installation and Setup

1. Clone or download the repository.
2. Open DesiZaika.slnx in Visual Studio 2026.
3. Connect to (localdb)\MSSQLLocalDB using SQL Server
   Object Explorer.
4. Execute SQLQuery1.sql to create the database and tables.
5. Restore NuGet packages and build the solution.
6. Press F5 to run the application.

## Future Improvements

- User authentication.
- Printable receipts.
- Sales reports.
- Inventory management.
- Online ordering.

## Developed By

Ilsa Rehmat Bediya & Manal Fayyaz

Vanier College – Fall 2026
