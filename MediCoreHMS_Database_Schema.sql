-- MediCore HMS Database Schema
-- Generated from EF Core Entity Model
-- Run this script in PostgreSQL (pgAdmin or psql) to create the database schema

-- Create database (run as postgres superuser)
-- CREATE DATABASE "MediCoreHMS" WITH ENCODING 'UTF8' LC_COLLATE 'en_US.UTF-8' LC_CTYPE 'en_US.UTF-8' TEMPLATE template0;

-- Connect to the database
-- \c MediCoreHMS

-- Create schemas
CREATE SCHEMA IF NOT EXISTS core;
CREATE SCHEMA IF NOT EXISTS security;
CREATE SCHEMA IF NOT EXISTS patient;
CREATE SCHEMA IF NOT EXISTS opd;
CREATE SCHEMA IF NOT EXISTS clinical;
CREATE SCHEMA IF NOT EXISTS ipd;
CREATE SCHEMA IF NOT EXISTS nursing;
CREATE SCHEMA IF NOT EXISTS billing;
CREATE SCHEMA IF NOT EXISTS pharmacy;
CREATE SCHEMA IF NOT EXISTS laboratory;
CREATE SCHEMA IF NOT EXISTS radiology;
CREATE SCHEMA IF NOT EXISTS inventory;
CREATE SCHEMA IF NOT EXISTS accounts;
CREATE SCHEMA IF NOT EXISTS hr;
CREATE SCHEMA IF NOT EXISTS configuration;
CREATE SCHEMA IF NOT EXISTS reporting;

-- Enable UUID extension
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- ============================================
-- CORE SCHEMA TABLES
-- ============================================

-- core.hospitals
CREATE TABLE core.hospitals (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(100) NOT NULL,
    address VARCHAR(500),
    city VARCHAR(100),
    state VARCHAR(100),
    postal_code VARCHAR(20),
    phone_number VARCHAR(20),
    email VARCHAR(100),
    website VARCHAR(100),
    license_number VARCHAR(50),
    gst_number VARCHAR(20),
    logo_url VARCHAR(500),
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- core.branches
CREATE TABLE core.branches (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    hospital_id UUID NOT NULL REFERENCES core.hospitals(id),
    name VARCHAR(100) NOT NULL,
    address VARCHAR(500),
    city VARCHAR(100),
    state VARCHAR(100),
    postal_code VARCHAR(20),
    phone_number VARCHAR(20),
    email VARCHAR(100),
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- core.departments
CREATE TABLE core.departments (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    branch_id UUID NOT NULL REFERENCES core.branches(id),
    name VARCHAR(100) NOT NULL,
    description TEXT,
    ward_type VARCHAR(50),
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- core.wards
CREATE TABLE core.wards (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    department_id UUID NOT NULL REFERENCES core.departments(id),
    name VARCHAR(100) NOT NULL,
    ward_type VARCHAR(50),
    total_beds INTEGER DEFAULT 0,
    occupied_beds INTEGER DEFAULT 0,
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- ============================================
-- SECURITY SCHEMA TABLES
-- ============================================

-- security.users
CREATE TABLE security.users (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    username VARCHAR(100) NOT NULL UNIQUE,
    email VARCHAR(100) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    profile_picture_url VARCHAR(500),
    is_active BOOLEAN DEFAULT true,
    failed_login_attempts INTEGER DEFAULT 0,
    lockout_end TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active'
);

-- security.roles
CREATE TABLE security.roles (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(200),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active'
);

-- security.permissions
CREATE TABLE security.permissions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(200),
    module VARCHAR(50),
    action VARCHAR(50),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active'
);


-- security.role_permissions
CREATE TABLE security.role_permissions (
    role_id UUID NOT NULL REFERENCES security.roles(id),
    permission_id UUID NOT NULL REFERENCES security.permissions(id),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    PRIMARY KEY (role_id, permission_id)
);

-- security.user_roles
CREATE TABLE security.user_roles (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    user_id UUID NOT NULL REFERENCES security.users(id),
    role_id UUID NOT NULL REFERENCES security.roles(id),
    assigned_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    assigned_by UUID,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active',
    UNIQUE(user_id, role_id)
);

-- security.login_attempts
CREATE TABLE security.login_attempts (
    id BIGSERIAL PRIMARY KEY,
    username VARCHAR(100) NOT NULL,
    succeeded BOOLEAN NOT NULL,
    ip_address VARCHAR(45),
    user_agent TEXT,
    reason VARCHAR(100),
    attempt_time TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- security.refresh_tokens
CREATE TABLE security.refresh_tokens (
    token VARCHAR(500) PRIMARY KEY,
    user_id UUID NOT NULL REFERENCES security.users(id),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    expires_at TIMESTAMP WITH TIME ZONE NOT NULL,
    revoked_at TIMESTAMP WITH TIME ZONE,
    replaced_by_token VARCHAR(500),
    ip_address VARCHAR(45),
    user_agent TEXT
);

-- security.audit_logs
CREATE TABLE security.audit_logs (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    entity_id UUID NOT NULL,
    entity_type VARCHAR(100) NOT NULL,
    action VARCHAR(50) NOT NULL,
    details TEXT,
    performed_by UUID NOT NULL,
    performed_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    related_entity_id UUID,
    ip_address VARCHAR(45)
);

-- ============================================
-- PATIENT SCHEMA TABLES
-- ============================================

-- patient.patients
CREATE TABLE patient.patients (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    uhid VARCHAR(50) NOT NULL UNIQUE,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    date_of_birth DATE NOT NULL,
    gender VARCHAR(20) NOT NULL,
    blood_group VARCHAR(10),
    marital_status VARCHAR(30),
    nationality VARCHAR(50),
    address TEXT NOT NULL,
    phone_number VARCHAR(20) NOT NULL,
    email VARCHAR(100),
    emergency_contact_name VARCHAR(100),
    emergency_contact_phone VARCHAR(20),
    emergency_contact_relation VARCHAR(50),
    allergies TEXT,
    medical_history TEXT,
    existing_diseases TEXT,
    previous_surgeries TEXT,
    abha_id VARCHAR(50),
    abha_verified BOOLEAN DEFAULT false,
    profile_picture_url VARCHAR(500),
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);


-- patient.patient_identifiers
CREATE TABLE patient.patient_identifiers (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    identifier_type VARCHAR(50) NOT NULL,
    identifier_value VARCHAR(50) NOT NULL,
    issuing_authority VARCHAR(100),
    notes TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active',
    UNIQUE(identifier_type, identifier_value)
);

-- patient.patient_visits
CREATE TABLE patient.patient_visits (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    department_id UUID NOT NULL REFERENCES core.departments(id),
    visit_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    visit_type VARCHAR(50) NOT NULL,
    chief_complaint TEXT,
    vitals_recorded TEXT,
    diagnosis TEXT,
    status VARCHAR(50) DEFAULT 'Completed',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- patient.clinical_notes
CREATE TABLE patient.clinical_notes (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    title VARCHAR(500) NOT NULL,
    content TEXT NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active'
);

-- patient.clinical_amendments
CREATE TABLE patient.clinical_amendments (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    original_clinical_note_id UUID NOT NULL REFERENCES patient.clinical_notes(id),
    amended_by UUID NOT NULL,
    original_content TEXT NOT NULL,
    amended_content TEXT NOT NULL,
    amendment_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    reason VARCHAR(500) NOT NULL,
    status VARCHAR(50) DEFAULT 'Pending',
    approved_at TIMESTAMP WITH TIME ZONE,
    approved_by UUID
);

-- patient.patient_identifiers (UHID, ABHA, MRN, etc.)
CREATE TABLE patient.patient_identifiers (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    identifier_type VARCHAR(50) NOT NULL,
    identifier_value VARCHAR(50) NOT NULL,
    issuing_authority VARCHAR(100),
    notes TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active',
    UNIQUE(identifier_type, identifier_value)
);

-- ============================================
-- OPD SCHEMA TABLES
-- ============================================

-- opd.appointments
CREATE TABLE opd.appointments (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    doctor_id UUID NOT NULL REFERENCES hr.doctors(id),
    department_id UUID NOT NULL REFERENCES core.departments(id),
    appointment_date TIMESTAMP WITH TIME ZONE NOT NULL,
    status VARCHAR(50) DEFAULT 'Scheduled',
    priority VARCHAR(20) DEFAULT 'Normal',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- opd.queue_tokens
CREATE TABLE opd.queue_tokens (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    appointment_id UUID NOT NULL REFERENCES opd.appointments(id),
    token_number INTEGER NOT NULL,
    token_date DATE NOT NULL DEFAULT CURRENT_DATE,
    status VARCHAR(50) DEFAULT 'Waiting',
    called_at TIMESTAMP WITH TIME ZONE,
    completed_at TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- CLINICAL SCHEMA TABLES
-- ============================================

-- clinical.clinical_notes
CREATE TABLE clinical.clinical_notes (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    appointment_id UUID REFERENCES opd.appointments(id),
    doctor_id UUID NOT NULL REFERENCES hr.doctors(id),
    title VARCHAR(500) NOT NULL,
    content TEXT NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    status VARCHAR(50) DEFAULT 'Active'
);

-- clinical.clinical_amendments
CREATE TABLE clinical.clinical_amendments (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    original_clinical_note_id UUID NOT NULL REFERENCES clinical.clinical_notes(id),
    amended_by UUID NOT NULL,
    original_content TEXT NOT NULL,
    amended_content TEXT NOT NULL,
    amendment_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    reason VARCHAR(500) NOT NULL,
    status VARCHAR(50) DEFAULT 'Pending',
    approved_at TIMESTAMP WITH TIME ZONE,
    approved_by UUID
);

-- ============================================
-- IPD SCHEMA TABLES
-- ============================================

-- ipd.admissions
CREATE TABLE ipd.admissions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    ward_id UUID NOT NULL REFERENCES core.wards(id),
    doctor_id UUID NOT NULL REFERENCES hr.doctors(id),
    admission_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    discharge_date TIMESTAMP WITH TIME ZONE,
    admission_type VARCHAR(50) DEFAULT 'Emergency',
    status VARCHAR(50) DEFAULT 'Admitted',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- ipd.patient_visits
CREATE TABLE ipd.patient_visits (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    department_id UUID NOT NULL REFERENCES core.departments(id),
    visit_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    visit_type VARCHAR(100) NOT NULL,
    chief_complaint TEXT,
    vitals_recorded TEXT,
    diagnosis TEXT,
    status VARCHAR(50) DEFAULT 'Completed',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- ============================================
-- HR SCHEMA TABLES
-- ============================================

-- hr.doctors
CREATE TABLE hr.doctors (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    specialization VARCHAR(100),
    qualification VARCHAR(200),
    gender VARCHAR(20),
    contact_number VARCHAR(20),
    email VARCHAR(100),
    hospital_id UUID NOT NULL REFERENCES core.hospitals(id),
    department_id UUID REFERENCES core.departments(id),
    license_number VARCHAR(50),
    experience_years INTEGER,
    consultation_fee DECIMAL(10,2),
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- hr.employees
CREATE TABLE hr.employees (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    employee_code VARCHAR(50) NOT NULL UNIQUE,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    email VARCHAR(100),
    phone VARCHAR(20),
    department_id UUID REFERENCES core.departments(id),
    designation VARCHAR(100),
    joining_date DATE,
    salary DECIMAL(12,2),
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- ============================================
-- PHARMACY SCHEMA TABLES
-- ============================================

-- pharmacy.medicines
CREATE TABLE pharmacy.medicines (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(200) NOT NULL,
    generic_name VARCHAR(200),
    brand_name VARCHAR(200),
    category VARCHAR(100),
    manufacturer VARCHAR(200),
    unit VARCHAR(50),
    strength VARCHAR(100),
    hsn_code VARCHAR(20),
    gst_rate DECIMAL(5,2),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- pharmacy.medicine_batches
CREATE TABLE pharmacy.medicine_batches (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    medicine_id UUID NOT NULL REFERENCES pharmacy.medicines(id),
    batch_number VARCHAR(100) NOT NULL,
    manufacturing_date DATE NOT NULL,
    expiry_date DATE NOT NULL,
    quantity INTEGER NOT NULL DEFAULT 0,
    unit_price DECIMAL(12,2) NOT NULL,
    mrp DECIMAL(12,2) NOT NULL,
    supplier_id UUID,
    purchase_order_id UUID,
    received_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID,
    UNIQUE(medicine_id, batch_number)
);

-- pharmacy.prescriptions
CREATE TABLE pharmacy.prescriptions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    doctor_id UUID NOT NULL REFERENCES hr.doctors(id),
    appointment_id UUID REFERENCES opd.appointments(id),
    prescription_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    notes TEXT,
    status VARCHAR(50) DEFAULT 'Active',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- pharmacy.prescription_items
CREATE TABLE pharmacy.prescription_items (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    prescription_id UUID NOT NULL REFERENCES pharmacy.prescriptions(id),
    medicine_id UUID NOT NULL REFERENCES pharmacy.medicines(id),
    dosage VARCHAR(100),
    frequency VARCHAR(100),
    duration VARCHAR(100),
    instructions TEXT,
    quantity INTEGER DEFAULT 1,
    unit_price DECIMAL(12,2),
    total_price DECIMAL(12,2),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- pharmacy.invoices
CREATE TABLE pharmacy.invoices (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    invoice_number VARCHAR(50) NOT NULL UNIQUE,
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    invoice_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    total_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    paid_amount DECIMAL(18,2) DEFAULT 0,
    balance_amount DECIMAL(18,2) DEFAULT 0,
    status VARCHAR(50) DEFAULT 'Pending',
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- ============================================
-- LABORATORY SCHEMA TABLES
-- ============================================

-- laboratory.lab_tests
CREATE TABLE laboratory.lab_tests (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(200) NOT NULL,
    category VARCHAR(100),
    sub_category VARCHAR(100),
    description TEXT,
    unit VARCHAR(50),
    reference_range_min DECIMAL(12,2),
    reference_range_max DECIMAL(12,2),
    reference_unit VARCHAR(50),
    normal_range_text VARCHAR(200),
    price DECIMAL(12,2),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- laboratory.lab_orders
CREATE TABLE laboratory.lab_orders (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    doctor_id UUID NOT NULL REFERENCES hr.doctors(id),
    appointment_id UUID REFERENCES opd.appointments(id),
    order_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    status VARCHAR(50) DEFAULT 'Ordered',
    priority VARCHAR(20) DEFAULT 'Normal',
    notes TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- laboratory.lab_order_items
CREATE TABLE laboratory.lab_order_items (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    lab_order_id UUID NOT NULL REFERENCES laboratory.lab_orders(id),
    lab_test_id UUID NOT NULL REFERENCES laboratory.lab_tests(id),
    status VARCHAR(50) DEFAULT 'Pending',
    sample_collected_at TIMESTAMP WITH TIME ZONE,
    result_value TEXT,
    result_text TEXT,
    is_abnormal BOOLEAN DEFAULT false,
    verified_by UUID REFERENCES hr.doctors(id),
    verified_at TIMESTAMP WITH TIME ZONE,
    notes TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE
);

-- ============================================
-- BILLING SCHEMA TABLES
-- ============================================

-- billing.invoices
CREATE TABLE billing.invoices (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    invoice_number VARCHAR(50) NOT NULL UNIQUE,
    patient_id UUID NOT NULL REFERENCES patient.patients(id),
    invoice_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    total_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    paid_amount DECIMAL(18,2) DEFAULT 0,
    balance_amount DECIMAL(18,2) DEFAULT 0,
    status VARCHAR(50) DEFAULT 'Pending',
    due_date DATE,
    notes TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID,
    updated_at TIMESTAMP WITH TIME ZONE,
    updated_by UUID
);

-- billing.invoice_items
CREATE TABLE billing.invoice_items (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    invoice_id UUID NOT NULL REFERENCES billing.invoices(id),
    item_type VARCHAR(50) NOT NULL,
    item_id UUID NOT NULL,
    description TEXT,
    quantity INTEGER DEFAULT 1,
    unit_price DECIMAL(18,2) NOT NULL,
    discount_amount DECIMAL(18,2) DEFAULT 0,
    tax_amount DECIMAL(18,2) DEFAULT 0,
    total_amount DECIMAL(18,2) NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- billing.payments
CREATE TABLE billing.payments (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    invoice_id UUID NOT NULL REFERENCES billing.invoices(id),
    payment_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    amount DECIMAL(18,2) NOT NULL,
    payment_mode VARCHAR(50) NOT NULL,
    reference_number VARCHAR(100),
    received_by UUID,
    notes TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by UUID
);

-- ============================================
-- INDEXES FOR PERFORMANCE
-- ============================================

-- Patient indexes
CREATE INDEX idx_patients_uhid ON patient.patients(uhid);
CREATE INDEX idx_patients_phone ON patient.patients(phone_number);
CREATE INDEX idx_patients_name ON patient.patients(last_name, first_name);
CREATE INDEX idx_patients_dob ON patient.patients(date_of_birth);
CREATE INDEX idx_patients_status ON patient.patients(status);

-- Appointment indexes
CREATE INDEX idx_appointments_patient ON opd.appointments(patient_id);
CREATE INDEX idx_appointments_doctor ON opd.appointments(doctor_id);
CREATE INDEX idx_appointments_date ON opd.appointments(appointment_date);
CREATE INDEX idx_appointments_status ON opd.appointments(status);

-- Patient visit indexes
CREATE INDEX idx_patient_visits_patient ON patient.patient_visits(patient_id);
CREATE INDEX idx_patient_visits_date ON patient.patient_visits(visit_date);
CREATE INDEX idx_patient_visits_dept ON patient.patient_visits(department_id);

-- Appointment indexes
CREATE INDEX idx_appointments_doctor_date ON opd.appointments(doctor_id, appointment_date);
CREATE INDEX idx_appointments_patient_date ON opd.appointments(patient_id, appointment_date);

-- Invoice indexes
CREATE INDEX idx_invoices_patient ON billing.invoices(patient_id);
CREATE INDEX idx_invoices_date ON billing.invoices(invoice_date);
CREATE INDEX idx_invoices_status ON billing.invoices(status);

-- Payment indexes
CREATE INDEX idx_payments_invoice ON billing.payments(invoice_id);
CREATE INDEX idx_payments_date ON billing.payments(payment_date);

-- Inventory indexes
CREATE INDEX idx_medicine_batches_medicine ON pharmacy.medicine_batches(medicine_id);
CREATE INDEX idx_medicine_batches_expiry ON pharmacy.medicine_batches(expiry_date);
CREATE INDEX idx_medicine_batches_batch ON pharmacy.medicine_batches(batch_number);

-- Patient identifier indexes
CREATE INDEX idx_patient_identifiers_patient ON patient.patient_identifiers(patient_id);
CREATE INDEX idx_patient_identifiers_type_value ON patient.patient_identifiers(identifier_type, identifier_value);

-- ============================================
-- FOREIGN KEY CONSTRAINTS (Additional)
-- ============================================

-- Already defined in CREATE TABLE statements above

-- ============================================
-- DEFAULT DATA / SEED DATA
-- ============================================

-- Insert default roles
INSERT INTO security.roles (id, name, description, status) VALUES
(gen_random_uuid(), 'Super Admin', 'Full system access', 'Active'),
(gen_random_uuid(), 'Hospital Admin', 'Hospital administration access', 'Active'),
(gen_random_uuid(), 'Receptionist', 'Patient registration and appointments', 'Active'),
(gen_random_uuid(), 'Doctor', 'Patient consultation and clinical notes', 'Active'),
(gen_random_uuid(), 'Nurse', 'Patient care and nursing notes', 'Active'),
(gen_random_uuid(), 'Pharmacist', 'Pharmacy management and dispensing', 'Active'),
(gen_random_uuid(), 'Lab Technician', 'Laboratory test management', 'Active'),
(gen_random_uuid(), 'Pathologist', 'Lab result verification', 'Active'),
(gen_random_uuid(), 'Radiologist', 'Radiology reports', 'Active'),
(gen_random_uuid(), 'Billing Executive', 'Billing and payments', 'Active'),
(gen_random_uuid(), 'Accountant', 'Accounting and financial reports', 'Active'),
(gen_random_uuid(), 'HR Manager', 'Human resources management', 'Active'),
(gen_random_uuid(), 'Store Manager', 'Inventory and store management', 'Active'),
(gen_random_uuid(), 'OT Staff', 'Operation theater staff', 'Active'),
(gen_random_uuid(), 'ICU Staff', 'ICU patient care', 'Active')
ON CONFLICT (name) DO NOTHING;

-- Insert default permissions
INSERT INTO security.permissions (id, name, description, module, action, status) VALUES
(gen_random_uuid(), 'Patient.Create', 'Create new patient records', 'Patient', 'Create', 'Active'),
(gen_random_uuid(), 'Patient.Read', 'View patient records', 'Patient', 'Read', 'Active'),
(gen_random_uuid(), 'Patient.Update', 'Update patient records', 'Patient', 'Update', 'Active'),
(gen_random_uuid(), 'Patient.Delete', 'Delete patient records', 'Patient', 'Delete', 'Active'),
(gen_random_uuid(), 'Appointment.Create', 'Create appointments', 'OPD', 'Create', 'Active'),
(gen_random_uuid(), 'Appointment.Read', 'View appointments', 'OPD', 'Read', 'Active'),
(gen_random_uuid(), 'Appointment.Update', 'Update appointments', 'OPD', 'Update', 'Active'),
(gen_random_uuid(), 'Appointment.Delete', 'Cancel appointments', 'OPD', 'Delete', 'Active'),
(gen_random_uuid(), 'ClinicalNote.Create', 'Create clinical notes', 'Clinical', 'Create', 'Active'),
(gen_random_uuid(), 'ClinicalNote.Read', 'View clinical notes', 'Clinical', 'Read', 'Active'),
(gen_random_uuid(), 'ClinicalNote.Update', 'Update clinical notes', 'Clinical', 'Update', 'Active'),
(gen_random_uuid(), 'Prescription.Create', 'Create prescriptions', 'Pharmacy', 'Create', 'Active'),
(gen_random_uuid(), 'Prescription.Read', 'View prescriptions', 'Pharmacy', 'Read', 'Active'),
(gen_random_uuid(), 'Billing.Create', 'Create invoices', 'Billing', 'Create', 'Active'),
(gen_random_uuid(), 'Billing.Read', 'View invoices', 'Billing', 'Read', 'Active'),
(gen_random_uuid(), 'Billing.Update', 'Update invoices', 'Billing', 'Update', 'Active'),
(gen_random_uuid(), 'Payment.Create', 'Record payments', 'Billing', 'Create', 'Active'),
(gen_random_uuid(), 'Payment.Read', 'View payments', 'Billing', 'Read', 'Active'),
(gen_random_uuid(), 'Inventory.Create', 'Manage inventory', 'Pharmacy', 'Create', 'Active'),
(gen_random_uuid(), 'Inventory.Read', 'View inventory', 'Pharmacy', 'Read', 'Active'),
(gen_random_uuid(), 'LabOrder.Create', 'Create lab orders', 'Laboratory', 'Create', 'Active'),
(gen_random_uuid(), 'LabOrder.Read', 'View lab orders', 'Laboratory', 'Read', 'Active'),
(gen_random_uuid(), 'LabResult.Create', 'Enter lab results', 'Laboratory', 'Create', 'Active'),
(gen_random_uuid(), 'LabResult.Verify', 'Verify lab results', 'Laboratory', 'Update', 'Active'),
(gen_random_uuid(), 'Admission.Create', 'Create admissions', 'IPD', 'Create', 'Active'),
(gen_random_uuid(), 'Admission.Read', 'View admissions', 'IPD', 'Read', 'Active'),
(gen_random_uuid(), 'User.Manage', 'Manage users and roles', 'Security', 'Manage', 'Active'),
(gen_random_uuid(), 'Role.Manage', 'Manage roles and permissions', 'Security', 'Manage', 'Active'),
(gen_random_uuid(), 'Report.View', 'View reports', 'Reporting', 'Read', 'Active'),
(gen_random_uuid(), 'Report.Export', 'Export reports', 'Reporting', 'Export', 'Active')
ON CONFLICT (name) DO NOTHING;

-- Assign all permissions to Super Admin role
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Super Admin'
ON CONFLICT DO NOTHING;

-- Assign common permissions to Hospital Admin
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Hospital Admin' AND p.module IN ('Patient', 'OPD', 'Clinical', 'Pharmacy', 'Billing', 'Laboratory', 'IPD', 'Reporting')
ON CONFLICT DO NOTHING;

-- Assign doctor permissions
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Doctor' AND p.module IN ('Patient', 'OPD', 'Clinical', 'Pharmacy', 'Laboratory', 'IPD')
ON CONFLICT DO NOTHING;

-- Assign nurse permissions
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Nurse' AND p.module IN ('Patient', 'OPD', 'Clinical', 'IPD')
ON CONFLICT DO NOTHING;

-- Assign receptionist permissions
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Receptionist' AND p.module IN ('Patient', 'OPD', 'Billing')
ON CONFLICT DO NOTHING;

-- Assign pharmacist permissions
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Pharmacist' AND p.module IN ('Pharmacy', 'Inventory', 'Billing')
ON CONFLICT DO NOTHING;

-- Assign lab technician permissions
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Lab Technician' AND p.module IN ('Laboratory', 'Patient')
ON CONFLICT DO NOTHING;

-- Assign billing executive permissions
INSERT INTO security.role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM security.roles r, security.permissions p
WHERE r.name = 'Billing Executive' AND p.module IN ('Billing', 'Patient')
ON CONFLICT DO NOTHING;

-- ============================================
-- END OF SCRIPT
-- ============================================

-- Verify tables created
-- \dt *.*
