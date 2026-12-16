CREATE TABLE IF NOT EXISTS admins (
	id            INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	username      VARCHAR(100) NOT NULL,
	email         VARCHAR(255) NOT NULL,
	password_hash VARCHAR(255) NOT NULL,
	UNIQUE KEY uq_admins_username (username),
	UNIQUE KEY uq_admins_email (email)
);


CREATE TABLE IF NOT EXISTS categories (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name VARCHAR(255) NOT NULL,
	UNIQUE KEY uq_categories_name (name)
);

CREATE TABLE IF NOT EXISTS vendors (
	id   INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name VARCHAR(255) NOT NULL,
	UNIQUE KEY uq_vendors_name (name)
);

CREATE TABLE IF NOT EXISTS sizes (
	id   INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name VARCHAR(50) NOT NULL,
	UNIQUE KEY uq_sizes_name (name)
);

CREATE TABLE IF NOT EXISTS colors (
	id   INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name VARCHAR(50) NOT NULL,
	UNIQUE KEY uq_colors_name (name)
);

CREATE TABLE IF NOT EXISTS tags (
	id   INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name VARCHAR(50) NOT NULL,
	UNIQUE KEY uq_tags_name (name)
);

CREATE TABLE IF NOT EXISTS shipping_methods (
	id    INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name  VARCHAR(255) NOT NULL,
	price DECIMAL(10,2) NOT NULL DEFAULT 0,
	CONSTRAINT chk_shipping_price CHECK (price >= 0)
);

CREATE TABLE IF NOT EXISTS payment_types (
	id   INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name VARCHAR(255) NOT NULL
);


CREATE TABLE IF NOT EXISTS products (
	id               INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	name             VARCHAR(255) NOT NULL,
	description      TEXT,
	price            DECIMAL(10,2) NOT NULL,
	discount_percent DECIMAL(5,2)  NOT NULL DEFAULT 0,
	vat_percent      DECIMAL(5,2)  NOT NULL DEFAULT 21,
	stocked_amount   INT  NOT NULL DEFAULT 0,
	vendor_id        INT  NULL,
	sku              VARCHAR(64)   NULL,
	created_at       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
	UNIQUE KEY uq_products_sku (sku),
	CONSTRAINT fk_products_vendor FOREIGN KEY (vendor_id) REFERENCES vendors (id) ON DELETE SET NULL,
	CONSTRAINT chk_products_price CHECK (price >= 0),
	CONSTRAINT chk_products_discount CHECK (discount_percent BETWEEN 0 AND 100),
	CONSTRAINT chk_products_vat CHECK (vat_percent BETWEEN 0 AND 100)
);

CREATE TABLE IF NOT EXISTS product_images (
	id          INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	product_id  INT NOT NULL,
	path        VARCHAR(500) NOT NULL,
	is_primary  BOOLEAN NOT NULL DEFAULT FALSE,
	sort_order  INT NOT NULL DEFAULT 0,
	primary_for_product INT AS (IF(is_primary, product_id, NULL)) STORED,
	UNIQUE KEY uq_product_images_primary (primary_for_product),
	CONSTRAINT fk_product_images_product FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS product_categories (
    id  INT NOT NULL  PRIMARY KEY,
	product_id  INT NOT NULL,
	category_id INT NOT NULL,
	KEY ix_product_categories_category (category_id),
	CONSTRAINT fk_pc_product  FOREIGN KEY (product_id)  REFERENCES products (id)   ON DELETE CASCADE,
	CONSTRAINT fk_pc_category FOREIGN KEY (category_id) REFERENCES categories (id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS sizes_products (
    id  INT NOT NULL  PRIMARY KEY,
	product_id INT NOT NULL,
	size_id    INT NOT NULL,
	KEY ix_sizes_products_size (size_id),
	CONSTRAINT fk_sp_product FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
	CONSTRAINT fk_sp_size    FOREIGN KEY (size_id)    REFERENCES sizes (id)    ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS colors_products (
    id  INT NOT NULL  PRIMARY KEY,
	product_id INT NOT NULL,
	color_id   INT NOT NULL,
	KEY ix_colors_products_color (color_id),
	CONSTRAINT fk_cp_product FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
	CONSTRAINT fk_cp_color   FOREIGN KEY (color_id)   REFERENCES colors (id)   ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS tags_products (
    id  INT NOT NULL  PRIMARY KEY,
	product_id INT NOT NULL,
	tag_id     INT NOT NULL,
	KEY ix_tags_products_tag (tag_id),
	CONSTRAINT fk_tp_product FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
	CONSTRAINT fk_tp_tag     FOREIGN KEY (tag_id)     REFERENCES tags (id)     ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS reviews (
	id          INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	product_id  INT NOT NULL,
	author_name VARCHAR(255) NOT NULL,
	message     TEXT,
	rating      TINYINT NOT NULL,
	created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT fk_reviews_product FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
	CONSTRAINT chk_reviews_rating CHECK (rating BETWEEN 1 AND 5)
);

CREATE TABLE IF NOT EXISTS addresses (
	id          INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	first_name  VARCHAR(255) NOT NULL,
	last_name   VARCHAR(255) NOT NULL,
	company     VARCHAR(255) NULL,
	address     VARCHAR(255) NOT NULL,
	apartment   VARCHAR(100) NULL,
	city        VARCHAR(255) NOT NULL,
	country     VARCHAR(100) NOT NULL,
	postal_code VARCHAR(20)  NOT NULL
);

CREATE TABLE IF NOT EXISTS orders (
	id                  INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	email_or_phone      VARCHAR(255) NOT NULL,
	shipping_method_id  INT NOT NULL,
	payment_type_id     INT NOT NULL,
	shipping_address_id INT NOT NULL,
	billing_address_id  INT NOT NULL,
	shipping_price      DECIMAL(10,2) NOT NULL DEFAULT 0,
	total_price         DECIMAL(10,2) NOT NULL,
	status              ENUM('new','paid','shipped','completed','cancelled') NOT NULL DEFAULT 'new',
	created_at          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	KEY ix_orders_created_at (created_at),
	CONSTRAINT fk_orders_shipping_method  FOREIGN KEY (shipping_method_id)  REFERENCES shipping_methods (id),
	CONSTRAINT fk_orders_payment_type     FOREIGN KEY (payment_type_id)     REFERENCES payment_types (id),
	CONSTRAINT fk_orders_shipping_address FOREIGN KEY (shipping_address_id) REFERENCES addresses (id),
	CONSTRAINT fk_orders_billing_address  FOREIGN KEY (billing_address_id)  REFERENCES addresses (id)
);

CREATE TABLE IF NOT EXISTS orders_products (
	id               INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	order_id         INT NOT NULL,
	product_id       INT NULL,
	product_name     VARCHAR(255) NOT NULL,
	size             VARCHAR(50)  NULL,
	color            VARCHAR(50)  NULL,
	unit_price       DECIMAL(10,2) NOT NULL,
	discount_percent DECIMAL(5,2)  NOT NULL DEFAULT 0,
	vat_percent      DECIMAL(5,2)  NOT NULL,
	amount           INT  NOT NULL,
	CONSTRAINT fk_op_order   FOREIGN KEY (order_id)   REFERENCES orders (id)   ON DELETE CASCADE,
	CONSTRAINT fk_op_product FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE SET NULL,
	CONSTRAINT chk_op_amount CHECK (amount > 0)
);

