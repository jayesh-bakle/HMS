# MediCore HMS User Guide

## Table of Contents
1. [Getting Started](#getting-started)
2. [User Interface](#user-interface)
3. [Navigation](#navigation)
4. [Patient Management](#patient-management)
5. [Clinical Module](#clinical-module)
6. [Billing Module](#billing-module)
7. [Inventory Module](#inventory-module)
8. [Reporting](#reporting)
9. [Settings](#settings)
10. [Troubleshooting](#troubleshooting)

## Getting Started
### Logging In
1. Launch MediCore HMS
2. Enter your username and password
3. Click "Sign In"
4. Select your role-based dashboard

### First Time Setup
- The first user to register becomes the Super Administrator
- All subsequent users must be assigned roles by an administrator
- Passwords must be at least 8 characters with mixed case and numbers

## User Interface
### Main Dashboard
The main dashboard provides an overview of:
- Today's appointments
- Pending admissions
- Inventory alerts
- Financial summaries

### Theme Selection
- Toggle between Light and Dark themes via the settings menu
- Themes automatically save per user
- High contrast mode available in accessibility settings

## Navigation
### Module Navigation
- Use the left-side navigation menu to switch between modules
- Each module has sub-menus for specific functionality
- Recent items are pinned at the top for quick access
- Breadcrumbs show current location within the application

### Search Functionality
- Global search available at the top right
- Search patients, appointments, medications, and more
- Filter results by date, department, or status
- Keyboard shortcut: `Ctrl + Shift + F`

## Patient Management

### Registering a New Patient
1. Navigate to `Patients` > `Add Patient`
2. Fill in the required fields:
   - Full name
   - Date of birth
   - Gender
   - Contact information
   - Address
   - Emergency contact
3. Click "Save Patient"
4. Assign a default department and physician

### Viewing Patient Details
1. Search for the patient using the global search
2. Select the patient from results
3. View comprehensive patient information:
   - Personal details
   - Medical history
   - Previous encounters
   - Active prescriptions
   - Billing information

### Updating Patient Information
1. Open patient details
2. Click "Edit Patient"
3. Modify the necessary fields
4. Click "Save Changes"
5. System logs the update with timestamp

## Clinical Module

### Creating a Clinical Encounter
1. Navigate to `Clinical` > `New Encounter`
2. Select the patient from the dropdown
3. Enter encounter details:
   - Date and time
   - Primary diagnosis
   - Symptoms
   - Examination findings
   - Plan and notes
4. Save the encounter
5. Order labs, radiology, or prescriptions as needed

### Ordering Lab Tests
1. Within a clinical encounter, click "Order Lab Test"
2. Select the test type from the catalog
3. Enter test-specific information
4. Assign to the patient
5. Laboratory receives notification and processes the test

### Viewing Lab Results
1. Navigate to `Laboratory` > `Results`
2. Filter by patient, test type, or status
3. Review results and add comments
4. Notify the ordering physician
5. Update patient records as appropriate

## Billing Module

### Creating a Bill
1. Navigate to `Billing` > `New Bill`
2. Select the patient
3. Add line items:
   - Consultation fees
   - Procedure charges
   - Medication costs
   - Lab test fees
   - Radiology costs
4. Apply insurance if applicable
5. Calculate total and generate invoice

### Processing Payments
1. Open the bill
2. Click "Receive Payment"
3. Enter payment details:
   - Payment method (cash, card, insurance)
   - Amount received
   - Transaction ID
   - Payment date
4. Update bill status
5. Generate receipt and notify patient

## Inventory Module

### Adding Stock
1. Navigate to `Inventory` > `Add Stock`
2. Select the product from catalog or add new
3. Enter quantity received
4. Set expiration date if applicable
5. Specify vendor and purchase order number
6. Save stock entry

### Managing Stock Levels
1. View current stock levels in the dashboard
2. Set minimum and maximum thresholds
3. Receive alerts when stock falls below minimum
4. Generate purchase orders for reordering
5. Track vendor performance and delivery times

## Reporting

### Generating Reports
1. Navigate to `Reports` > `Select Report Type`
2. Choose from available report templates:
   - Patient summary reports
   - Billing and financial reports
   - Inventory status reports
   - Clinical outcome reports
   - Staff performance reports
3. Select date range and filters
4. Generate and export

### Export Options
- **PDF**: Professional reports with QuestPDF
- **Excel**: ClosedXML formatted spreadsheets
- **Print**: Direct printing capabilities

## Settings

### User Preferences
- Theme selection (Light/Dark)
- Language preference (EN/HI/MR)
- Notification settings
- Dashboard widget customization

### System Settings
- Role-based access control configuration
- Backup schedule configuration
- Licensing management
- System integration settings

### Access Control
- Assign roles to users
- Permissions per module and function
- View audit logs of system activity
- Manage license keys and expiry

## Troubleshooting

### Common Issues

#### Login Problems
- Ensure correct username and password
- Check Caps Lock is off
- Verify internet connection for license validation
- Contact administrator for role assignments

#### Performance Issues
- Clear browser cache if applicable
- Check database connectivity
- Verify system requirements are met
- Contact support if performance persists

#### Report Generation Issues
- Ensure QuestPDF is properly referenced
- Check PDF export permissions
- Verify printer settings if printing
- Contact support for persistent issues

#### Backup/Restore Issues
- Verify backup directory permissions
- Check available disk space
- Ensure database is not in use during backup
- Contact support for restoration failures

### Support Contact
- Email: support@mcore-hms.com
- GitHub Issues: https://github.com/jayesh-bakle/HMS/issues
- Documentation: https://hermes-agent.nousresearch.com/docs

## Feedback
We value your feedback! Please share your experience and suggestions:
- In-app feedback form
- GitHub Discussions
- Support email listed above

---
**MediCore HMS v1.0.0** - Complete Hospital Management System
