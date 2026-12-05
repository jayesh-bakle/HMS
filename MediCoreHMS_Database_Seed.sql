-- Seed Data for MediCoreHMS Database
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- ============================================
-- 1. Hospitals
-- ============================================
INSERT INTO core.hospitals (id, name, address, city, state, postal_code, phone_number, email, status, created_at, created_by)
SELECT uuid_generate_v4(), 'MediCore General Hospital', '123 Health Street', 'New York', 'NY', '10001', '+1-212-555-0100', 'info@medicorehospital.com', 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM core.hospitals WHERE name = 'MediCore General Hospital');

INSERT INTO core.hospitals (id, name, address, city, state, postal_code, phone_number, email, status, created_at, created_by)
SELECT uuid_generate_v4(), 'MediCare City Clinic', '456 Medical Avenue', 'Los Angeles', 'CA', '90001', '+1-310-555-0200', 'contact@medicareclinic.com', 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM core.hospitals WHERE name = 'MediCare City Clinic');

-- ============================================
-- 2. Branches (reference hospitals)
-- ============================================
INSERT INTO core.branches (id, hospital_id, name, address, city, state, postal_code, phone_number, email, status, created_at, created_by)
SELECT uuid_generate_v4(), h.id, 'Main Branch', h.address, h.city, h.state, h.postal_code, h.phone_number, h.email, 'Active', CURRENT_TIMESTAMP, h.id
FROM core.hospitals h
WHERE h.name = 'MediCore General Hospital'
AND NOT EXISTS (SELECT 1 FROM core.branches b WHERE b.hospital_id = h.id AND b.name = 'Main Branch');

INSERT INTO core.branches (id, hospital_id, name, address, city, state, postal_code, phone_number, email, status, created_at, created_by)
SELECT uuid_generate_v4(), h.id, 'Main Branch', h.address, h.city, h.state, h.postal_code, h.phone_number, h.email, 'Active', CURRENT_TIMESTAMP, h.id
FROM core.hospitals h
WHERE h.name = 'MediCare City Clinic'
AND NOT EXISTS (SELECT 1 FROM core.branches b WHERE b.hospital_id = h.id AND b.name = 'Main Branch');

-- ============================================
-- 3. Departments (reference branches)
-- ============================================
WITH branch1 AS (SELECT id FROM core.branches WHERE name = 'Main Branch' LIMIT 1),
     hosp1 AS (SELECT id FROM core.hospitals WHERE name = 'MediCore General Hospital' LIMIT 1),
     hosp2 AS (SELECT id FROM core.hospitals WHERE name = 'MediCare City Clinic' LIMIT 1)
INSERT INTO core.departments (id, branch_id, name, description, status, created_at, created_by)
SELECT uuid_generate_v4(), b.id, 'Cardiology', 'Heart and cardiovascular care', 'Active', CURRENT_TIMESTAMP, b.id
FROM core.branches b
WHERE b.name = 'Main Branch'
AND NOT EXISTS (SELECT 1 FROM core.departments d WHERE d.branch_id = b.id AND d.name = 'Cardiology');

INSERT INTO core.departments (id, branch_id, name, description, status, created_at, created_by)
SELECT uuid_generate_v4(), b.id, 'Pediatrics', 'Child healthcare', 'Active', CURRENT_TIMESTAMP, b.id
FROM core.branches b
WHERE b.name = 'Main Branch'
AND NOT EXISTS (SELECT 1 FROM core.departments d WHERE d.branch_id = b.id AND d.name = 'Pediatrics');

INSERT INTO core.departments (id, branch_id, name, description, status, created_at, created_by)
SELECT uuid_generate_v4(), b.id, 'Emergency', 'Emergency and trauma care', 'Active', CURRENT_TIMESTAMP, b.id
FROM core.branches b
WHERE b.name = 'Main Branch'
AND NOT EXISTS (SELECT 1 FROM core.departments d WHERE d.branch_id = b.id AND d.name = 'Emergency');

-- Get branch2 for hospital 2
WITH branch2 AS (SELECT id FROM core.branches WHERE name = 'Main Branch' OFFSET 1 LIMIT 1)
INSERT INTO core.departments (id, branch_id, name, description, status, created_at, created_by)
SELECT uuid_generate_v4(), b.id, 'General Medicine', 'General medicine', 'Active', CURRENT_TIMESTAMP, b.id
FROM core.branches b
WHERE b.name = 'Main Branch'
AND b.id NOT IN (SELECT id FROM core.branches WHERE name = 'Main Branch' LIMIT 1)
AND NOT EXISTS (SELECT 1 FROM core.departments d WHERE d.branch_id = b.id AND d.name = 'General Medicine');

INSERT INTO core.departments (id, branch_id, name, description, status, created_at, created_by)
SELECT uuid_generate_v4(), b.id, 'Surgery', 'Surgical procedures', 'Active', CURRENT_TIMESTAMP, b.id
FROM core.branches b
WHERE b.name = 'Main Branch'
AND b.id NOT IN (SELECT id FROM core.branches WHERE name = 'Main Branch' LIMIT 1)
AND NOT EXISTS (SELECT 1 FROM core.departments d WHERE d.branch_id = b.id AND d.name = 'Surgery');

-- ============================================
-- 4. Wards (reference departments)
-- ============================================
INSERT INTO core.wards (id, department_id, name, ward_type, total_beds, occupied_beds, status, created_at, created_by)
SELECT uuid_generate_v4(), d.id, 'Cardiac Care Unit', 'ICU', 20, 5, 'Active', CURRENT_TIMESTAMP, d.id
FROM core.departments d
WHERE d.name = 'Cardiology'
AND NOT EXISTS (SELECT 1 FROM core.wards w WHERE w.department_id = d.id AND w.name = 'Cardiac Care Unit');

INSERT INTO core.wards (id, department_id, name, ward_type, total_beds, occupied_beds, status, created_at, created_by)
SELECT uuid_generate_v4(), d.id, 'Pediatric Ward', 'General', 15, 3, 'Active', CURRENT_TIMESTAMP, d.id
FROM core.departments d
WHERE d.name = 'Pediatrics'
AND NOT EXISTS (SELECT 1 FROM core.wards w WHERE w.department_id = d.id AND w.name = 'Pediatric Ward');

INSERT INTO core.wards (id, department_id, name, ward_type, total_beds, occupied_beds, status, created_at, created_by)
SELECT uuid_generate_v4(), d.id, 'Emergency Ward', 'Emergency', 10, 2, 'Active', CURRENT_TIMESTAMP, d.id
FROM core.departments d
WHERE d.name = 'Emergency'
AND NOT EXISTS (SELECT 1 FROM core.wards w WHERE w.department_id = d.id AND w.name = 'Emergency Ward');

INSERT INTO core.wards (id, department_id, name, ward_type, total_beds, occupied_beds, status, created_at, created_by)
SELECT uuid_generate_v4(), d.id, 'General Medicine Ward', 'General', 25, 8, 'Active', CURRENT_TIMESTAMP, d.id
FROM core.departments d
WHERE d.name = 'General Medicine'
AND NOT EXISTS (SELECT 1 FROM core.wards w WHERE w.department_id = d.id AND w.name = 'General Medicine Ward');

INSERT INTO core.wards (id, department_id, name, ward_type, total_beds, occupied_beds, status, created_at, created_by)
SELECT uuid_generate_v4(), d.id, 'Surgical Ward', 'General', 30, 12, 'Active', CURRENT_TIMESTAMP, d.id
FROM core.departments d
WHERE d.name = 'Surgery'
AND NOT EXISTS (SELECT 1 FROM core.wards w WHERE w.department_id = d.id AND w.name = 'Surgical Ward');

-- ============================================
-- 5. Users (correct columns: first_name, last_name, is_active)
-- ============================================
INSERT INTO security.users (id, username, email, password_hash, first_name, last_name, is_active, status, created_at, created_by)
SELECT uuid_generate_v4(), 'admin', 'admin@medicore.com', '$2a$11$8.K6F7.L9.M2.N3.O4.P5.Q6.R7.S8.T9.U0.V1.W2.X3.Y4.Z5', 'System', 'Admin', true, 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM security.users WHERE username = 'admin');

INSERT INTO security.users (id, username, email, password_hash, first_name, last_name, is_active, status, created_at, created_by)
SELECT uuid_generate_v4(), 'doctor1', 'doctor1@medicore.com', '$2a$11$8.K6F7.L9.M2.N3.O4.P5.Q6.R7.S8.T9.U0.V1.W2.X3.Y4.Z5', 'Sarah', 'Anderson', true, 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM security.users WHERE username = 'doctor1');

INSERT INTO security.users (id, username, email, password_hash, first_name, last_name, is_active, status, created_at, created_by)
SELECT uuid_generate_v4(), 'receptionist1', 'receptionist1@medicore.com', '$2a$11$8.K6F7.L9.M2.N3.O4.P5.Q6.R7.S8.T9.U0.V1.W2.X3.Y4.Z5', 'John', 'Reception', true, 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM security.users WHERE username = 'receptionist1');

INSERT INTO security.users (id, username, email, password_hash, first_name, last_name, is_active, status, created_at, created_by)
SELECT uuid_generate_v4(), 'nurse1', 'nurse1@medicore.com', '$2a$11$8.K6F7.L9.M2.N3.O4.P5.Q6.R7.S8.T9.U0.V1.W2.X3.Y4.Z5', 'Lisa', 'Nurse', true, 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM security.users WHERE username = 'nurse1');

-- ============================================
-- 6. Patient-User links (user_roles)
-- ============================================
INSERT INTO security.user_roles (id, user_id, role_id, created_at, created_by)
SELECT uuid_generate_v4(), u.id, r.id, CURRENT_TIMESTAMP, u.id
FROM security.users u, security.roles r
WHERE u.username = 'admin' AND r.name = 'Super Admin'
AND NOT EXISTS (SELECT 1 FROM security.user_roles ur WHERE ur.user_id = u.id AND ur.role_id = r.id);

INSERT INTO security.user_roles (id, user_id, role_id, created_at, created_by)
SELECT uuid_generate_v4(), u.id, r.id, CURRENT_TIMESTAMP, u.id
FROM security.users u, security.roles r
WHERE u.username = 'doctor1' AND r.name = 'Doctor'
AND NOT EXISTS (SELECT 1 FROM security.user_roles ur WHERE ur.user_id = u.id AND ur.role_id = r.id);

INSERT INTO security.user_roles (id, user_id, role_id, created_at, created_by)
SELECT uuid_generate_v4(), u.id, r.id, CURRENT_TIMESTAMP, u.id
FROM security.users u, security.roles r
WHERE u.username = 'receptionist1' AND r.name = 'Receptionist'
AND NOT EXISTS (SELECT 1 FROM security.user_roles ur WHERE ur.user_id = u.id AND ur.role_id = r.id);

INSERT INTO security.user_roles (id, user_id, role_id, created_at, created_by)
SELECT uuid_generate_v4(), u.id, r.id, CURRENT_TIMESTAMP, u.id
FROM security.users u, security.roles r
WHERE u.username = 'nurse1' AND r.name = 'Nurse'
AND NOT EXISTS (SELECT 1 FROM security.user_roles ur WHERE ur.user_id = u.id AND ur.role_id = r.id);

-- ============================================
-- 7. Patients
-- ============================================
INSERT INTO patient.patients (id, uhid, first_name, last_name, gender, date_of_birth, blood_group, mobile_number, email, address, status, created_at, created_by)
SELECT uuid_generate_v4(), 'UHID-1001', 'John', 'Doe', 'Male', '1985-03-15', 'O+', '+1-555-0101', 'john.doe@email.com', '123 Main Street, New York, NY 10001', 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM patient.patients WHERE uhid = 'UHID-1001');

INSERT INTO patient.patients (id, uhid, first_name, last_name, gender, date_of_birth, blood_group, mobile_number, email, address, status, created_at, created_by)
SELECT uuid_generate_v4(), 'UHID-1002', 'Jane', 'Smith', 'Female', '1990-07-22', 'A+', '+1-555-0102', 'jane.smith@email.com', '456 Oak Avenue, Los Angeles, CA 90001', 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM patient.patients WHERE uhid = 'UHID-1002');

INSERT INTO patient.patients (id, uhid, first_name, last_name, gender, date_of_birth, blood_group, mobile_number, email, address, status, created_at, created_by)
SELECT uuid_generate_v4(), 'UHID-1003', 'Robert', 'Johnson', 'Male', '1978-11-08', 'B-', '+1-555-0103', 'robert.j@email.com', '789 Pine Road, Chicago, IL 60601', 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM patient.patients WHERE uhid = 'UHID-1003');

INSERT INTO patient.patients (id, uhid, first_name, last_name, gender, date_of_birth, blood_group, mobile_number, email, address, status, created_at, created_by)
SELECT uuid_generate_v4(), 'UHID-1004', 'Emily', 'Davis', 'Female', '1995-01-30', 'AB+', '+1-555-0104', 'emily.d@email.com', '321 Elm Street, Houston, TX 77001', 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM patient.patients WHERE uhid = 'UHID-1004');

INSERT INTO patient.patients (id, uhid, first_name, last_name, gender, date_of_birth, blood_group, mobile_number, email, address, status, created_at, created_by)
SELECT uuid_generate_v4(), 'UHID-1005', 'Michael', 'Wilson', 'Male', '1982-09-12', 'O-', '+1-555-0105', 'michael.w@email.com', '654 Maple Drive, Phoenix, AZ 85001', 'Active', CURRENT_TIMESTAMP, uuid_generate_v4()
WHERE NOT EXISTS (SELECT 1 FROM patient.patients WHERE uhid = 'UHID-1005');

-- ============================================
-- 8. Doctors (need hospital_id and department_id)
-- ============================================
INSERT INTO hr.doctors (id, first_name, last_name, specialization, qualification, gender, contact_number, email, hospital_id, department_id, license_number, experience_years, consultation_fee, status, created_at, created_by)
SELECT uuid_generate_v4(), 'Sarah', 'Anderson', 'Cardiology', 'MD, Cardiology', 'Female', '+1-555-0201', 'sarah.anderson@medicore.com', h.id, d.id, 'LIC-CARD-001', 12, 250.00, 'Active', CURRENT_TIMESTAMP, h.id
FROM core.hospitals h, core.departments d
WHERE h.name = 'MediCore General Hospital' AND d.name = 'Cardiology'
AND NOT EXISTS (SELECT 1 FROM hr.doctors dr WHERE dr.email = 'sarah.anderson@medicore.com');

INSERT INTO hr.doctors (id, first_name, last_name, specialization, qualification, gender, contact_number, email, hospital_id, department_id, license_number, experience_years, consultation_fee, status, created_at, created_by)
SELECT uuid_generate_v4(), 'James', 'Roberts', 'Pediatrics', 'MD, Pediatrics', 'Male', '+1-555-0202', 'james.roberts@medicore.com', h.id, d.id, 'LIC-PED-002', 8, 180.00, 'Active', CURRENT_TIMESTAMP, h.id
FROM core.hospitals h, core.departments d
WHERE h.name = 'MediCore General Hospital' AND d.name = 'Pediatrics'
AND NOT EXISTS (SELECT 1 FROM hr.doctors dr WHERE dr.email = 'james.roberts@medicore.com');

INSERT INTO hr.doctors (id, first_name, last_name, specialization, qualification, gender, contact_number, email, hospital_id, department_id, license_number, experience_years, consultation_fee, status, created_at, created_by)
SELECT uuid_generate_v4(), 'Lisa', 'Chen', 'Emergency Medicine', 'MD, Emergency', 'Female', '+1-555-0203', 'lisa.chen@medicore.com', h.id, d.id, 'LIC-EM-003', 15, 220.00, 'Active', CURRENT_TIMESTAMP, h.id
FROM core.hospitals h, core.departments d
WHERE h.name = 'MediCore General Hospital' AND d.name = 'Emergency'
AND NOT EXISTS (SELECT 1 FROM hr.doctors dr WHERE dr.email = 'lisa.chen@medicore.com');

INSERT INTO hr.doctors (id, first_name, last_name, specialization, qualification, gender, contact_number, email, hospital_id, department_id, license_number, experience_years, consultation_fee, status, created_at, created_by)
SELECT uuid_generate_v4(), 'David', 'Miller', 'General Medicine', 'MD, Internal Medicine', 'Male', '+1-555-0204', 'david.miller@medicore.com', h.id, d.id, 'LIC-GM-004', 10, 150.00, 'Active', CURRENT_TIMESTAMP, h.id
FROM core.hospitals h, core.departments d
WHERE h.name = 'MediCare City Clinic' AND d.name = 'General Medicine'
AND NOT EXISTS (SELECT 1 FROM hr.doctors dr WHERE dr.email = 'david.miller@medicore.com');

INSERT INTO hr.doctors (id, first_name, last_name, specialization, qualification, gender, contact_number, email, hospital_id, department_id, license_number, experience_years, consultation_fee, status, created_at, created_by)
SELECT uuid_generate_v4(), 'Rachel', 'Green', 'Surgery', 'MS, Surgery', 'Female', '+1-555-0205', 'rachel.green@medicore.com', h.id, d.id, 'LIC-SURG-005', 14, 300.00, 'Active', CURRENT_TIMESTAMP, h.id
FROM core.hospitals h, core.departments d
WHERE h.name = 'MediCare City Clinic' AND d.name = 'Surgery'
AND NOT EXISTS (SELECT 1 FROM hr.doctors dr WHERE dr.email = 'rachel.green@medicore.com');

-- ============================================
-- Verification
-- ============================================
SELECT 'Hospitals' AS table_name, count(*) AS row_count FROM core.hospitals
UNION ALL SELECT 'Branches', count(*) FROM core.branches
UNION ALL SELECT 'Departments', count(*) FROM core.departments
UNION ALL SELECT 'Wards', count(*) FROM core.wards
UNION ALL SELECT 'Users', count(*) FROM security.users
UNION ALL SELECT 'UserRoles', count(*) FROM security.user_roles
UNION ALL SELECT 'Patients', count(*) FROM patient.patients
UNION ALL SELECT 'Doctors', count(*) FROM hr.doctors
UNION ALL SELECT 'Roles', count(*) FROM security.roles;
