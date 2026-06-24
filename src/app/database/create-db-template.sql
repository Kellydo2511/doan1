CREATE DATABASE coffee_management
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;
USE coffee_management;

-- ==========================
-- ROLES
-- ==========================
CREATE TABLE roles (
role_id INT AUTO_INCREMENT PRIMARY KEY,
role_name VARCHAR(50) NOT NULL UNIQUE
);

-- ==========================
-- USERS
-- ==========================
CREATE TABLE users (
user_id INT AUTO_INCREMENT PRIMARY KEY,
role_id INT NOT NULL,
username VARCHAR(50) NOT NULL UNIQUE,
password VARCHAR(255) NOT NULL,
fullname VARCHAR(100) NOT NULL,
phonenumber VARCHAR(20),
email VARCHAR(100),
user_created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
user_is_active BOOLEAN DEFAULT TRUE,
CONSTRAINT fk_user_role
    FOREIGN KEY (role_id)
    REFERENCES roles(role_id)


);

-- ==========================
-- CUSTOMERS
-- ==========================
CREATE TABLE customers (
customer_id INT AUTO_INCREMENT PRIMARY KEY,
customer_name VARCHAR(100) NOT NULL,
customer_phone VARCHAR(20) UNIQUE,
points INT DEFAULT 0,
created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- ==========================
-- TABLES
-- ==========================
CREATE TABLE coffee_tables (
table_id INT AUTO_INCREMENT PRIMARY KEY,
qr_url VARCHAR(255) NOT NULL,
table_number INT NOT NULL UNIQUE,
capacity INT NOT NULL,
status ENUM(
    'Available',
        'Occupied'
) DEFAULT 'Available'

);


-- ==========================
-- CATEGORIES
-- ==========================
CREATE TABLE categories (
category_id INT AUTO_INCREMENT PRIMARY KEY,
category_name VARCHAR(100) NOT NULL

);

-- ==========================
-- PRODUCTS
-- ==========================
CREATE TABLE products (
product_id INT AUTO_INCREMENT PRIMARY KEY,
category_id INT NOT NULL,
product_name VARCHAR(100) NOT NULL,
product_price DECIMAL(10,2) NOT NULL,
product_image VARCHAR(255),
product_description TEXT,
product_is_active BOOLEAN DEFAULT TRUE,
CONSTRAINT fk_product_category
    FOREIGN KEY (category_id)
    REFERENCES categories(category_id)


);

-- ==========================
-- ORDERS
-- ==========================
CREATE TABLE orders (
order_id INT AUTO_INCREMENT PRIMARY KEY,
customer_id INT NULL,
user_id INT NULL,
table_id INT NOT NULL,
order_source ENUM(
    'QR',
    'STAFF'
) NOT NULL,
status ENUM(
    'Pending',
    'Preparing',
    'Completed',
    'Paid',
    'Cancelled'
) DEFAULT 'Pending',
total_amount DECIMAL(10,2) DEFAULT 0,
cancel_reason VARCHAR(500),
cancelled_at DATETIME,
order_date DATETIME DEFAULT CURRENT_TIMESTAMP,
CONSTRAINT fk_order_customer
    FOREIGN KEY (customer_id)
    REFERENCES customers(customer_id),
CONSTRAINT fk_order_user
    FOREIGN KEY (user_id)
    REFERENCES users(user_id),
CONSTRAINT fk_order_table
    FOREIGN KEY (table_id)
    REFERENCES coffee_tables(table_id)

);

-- ==========================
-- ORDER DETAILS
-- ==========================
CREATE TABLE order_details (
order_detail_id INT AUTO_INCREMENT PRIMARY KEY,
order_id INT NOT NULL,
product_id INT NOT NULL,
quantity INT NOT NULL,
unit_price DECIMAL(10,2) NOT NULL,
subtotal DECIMAL(10,2) NOT NULL,
CONSTRAINT fk_detail_order
    FOREIGN KEY (order_id)
    REFERENCES orders(order_id)
    ON DELETE CASCADE,
CONSTRAINT fk_detail_product
    FOREIGN KEY (product_id)
    REFERENCES products(product_id)
);

-- ==========================
-- PAYMENTS
-- ==========================
CREATE TABLE payments (
payment_id INT AUTO_INCREMENT PRIMARY KEY,
order_id INT NOT NULL UNIQUE,
payment_amount DECIMAL(10,2) NOT NULL,
payment_method ENUM(
    'Tiền mặt',
    'Thẻ ngân hàng',
    'Tài khoản ngân hàng',
    'Ví điện tử'
) NOT NULL,

payment_status ENUM(
    'đang xử lý',
    'hoàn thành',
    'lỗi'
) DEFAULT 'hoàn thành',
payment_date DATETIME DEFAULT CURRENT_TIMESTAMP,
CONSTRAINT fk_payment_order
    FOREIGN KEY (order_id)
    REFERENCES orders(order_id)


);

-- ==========================
-- INDEXES
-- ==========================
CREATE INDEX idx_order_customer
ON orders(customer_id);

CREATE INDEX idx_order_table
ON orders(table_id);

CREATE INDEX idx_order_user
ON orders(user_id);

CREATE INDEX idx_detail_order
ON order_details(order_id);

CREATE INDEX idx_detail_product
ON order_details(product_id);

CREATE INDEX idx_product_category
ON products(category_id);


