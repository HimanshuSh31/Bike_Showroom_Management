# Bike Showroom Management System

A comprehensive Visual Basic .NET application for managing bike showroom operations including sales, inventory, customer information, and employee management.

## Features

### 📊 Sales Management
- **Vehicle Sales**: Track and manage vehicle sales transactions
- **Parts Sales**: Handle spare parts sales and inventory
- **Sales Reports**: Generate detailed sales reports with Crystal Reports

### 📦 Purchase Management
- **Vehicle Purchase**: Record vehicle purchases from suppliers
- **Parts Purchase**: Manage spare parts procurement
- **Stock Tracking**: Monitor inventory levels for vehicles and parts

### 👥 Customer Management
- **Customer Information**: Store and manage customer details
- **Search Functionality**: Find customers by ID or name
- **Update Records**: Modify customer information as needed
- **Delete Records**: Remove outdated customer entries

### 👨‍💼 Employee Management
- **Employee Information**: Maintain employee records
- **Designation Management**: Track employee roles and positions
- **Salary Management**: Record and track employee salaries
- **Search Options**: Find employees by ID, name, or designation

### 🔧 Service Management
- **Vehicle Servicing**: Track vehicle service history
- **Service Conditions**: Record vehicle condition assessments
- **Parts Requirements**: Manage parts needed for servicing
- **Customer Observations**: Store mechanic and customer feedback

### 📈 Reporting
- **Crystal Reports Integration**: Professional report generation
- **Purchase Reports**: Track purchase history
- **Sales Reports**: Analyze sales performance
- **Stock Reports**: Monitor inventory status

## Technology Stack

- **Language**: Visual Basic .NET
- **Database**: Microsoft Access (.mdb)
- **Reporting**: Crystal Reports
- **Framework**: .NET Framework

## Project Structure

```
AutoMobile Project/
├── Forms/
│   ├── 01 LOGIN.vb - User authentication
│   ├── 02 SPLASH.vb - Splash screen
│   ├── 03 frm_Mainmenu_form.vb - Main menu
│   ├── Sales Forms (04-07)
│   ├── Customer Forms (08-12)
│   ├── Employee Forms (13-24)
│   ├── Stock Forms (25-26)
│   ├── Service Forms (27-35)
│   └── Report Forms (36-41)
├── Resources/ - Images and assets
├── Database/
│   └── Automobile.mdb - Access database
└── Crystal Reports/ - Report templates
```

## Database Schema

The system uses multiple tables including:
- Customer Information
- Employee Information
- Vehicle Information
- Parts Information
- Sales Transactions
- Purchase Records
- Service Records
- Salary Information

## Installation

### Prerequisites
- Windows Operating System
- .NET Framework 4.0 or higher
- Microsoft Access Database Engine
- Crystal Reports Runtime

### Setup Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/bike-showroom-management.git
   cd bike-showroom-management
   ```

2. **Open the solution**
   - Open `AutoMobile Project.sln` in Visual Studio

3. **Build the project**
   - Build → Build Solution (or press `Ctrl+Shift+B`)

4. **Run the application**
   - Press `F5` to run in debug mode

### Database Configuration

The application uses `Automobile.mdb` located in the project directory. The connection string is defined in `myconnection.vb`:

```vb
Public con As New OleDb.OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Automobile.mdb")
```

## Usage

1. **Login**: Start the application and log in with valid credentials
2. **Main Menu**: Navigate through different modules using the main menu
3. **Data Entry**: Use respective forms to enter sales, purchase, or service data
4. **Reports**: Generate reports from the Reports menu

## Screenshots

*Add screenshots of your application here*

## Features in Detail

### Customer Management
- Add new customers with complete details
- Upload customer photos
- Search by ID or name
- Update existing records
- Delete customer records

### Employee Management
- Comprehensive employee information
- Qualification tracking
- Designation management
- Salary processing and tracking

### Inventory Management
- Real-time stock levels for vehicles
- Parts inventory tracking
- Low stock alerts
- Purchase and sales integration

### Service Management
- Complete service history
- Vehicle condition tracking
- Parts usage during servicing
- Customer and mechanic observations

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is open source and available under the [MIT License](LICENSE).

## Contact

**Himanshu Sharma**
- GitHub: [@YOUR_GITHUB_USERNAME](https://github.com/YOUR_GITHUB_USERNAME)
- LinkedIn: [Himanshu Sharma](https://www.linkedin.com/in/YOUR_LINKEDIN)

## Acknowledgments

- Built as a comprehensive showroom management solution
- Designed for efficient business operations
- Integrated reporting for better insights

---

⭐ If you find this project useful, please consider giving it a star!
