-- Zebra e-shop schema, MySQL 8.0.16+ (CHECK constraints are enforced from 8.0.16).
-- Tables are created parent-first so every FOREIGN KEY points at an existing table.
-- The cart lives in the session; an order is written from it at checkout (guest checkout, no customer accounts).

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS `zebra` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `zebra`;

-- ---------- Administration ----------

CREATE TABLE IF NOT EXISTS `admins` (
	`id`            INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`username`      VARCHAR(100) NOT NULL,
	`email`         VARCHAR(255) NOT NULL,
	`password_hash` VARCHAR(255) NOT NULL, -- store a hash (e.g. ASP.NET PasswordHasher), never the plain password
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_admins_username` (`username`),
	UNIQUE KEY `uq_admins_email` (`email`)
) ENGINE=InnoDB;

-- ---------- Lookup tables ----------

CREATE TABLE IF NOT EXISTS `categories` (
	`id`   INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name` VARCHAR(255) NOT NULL,
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_categories_name` (`name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `vendors` (
	`id`   INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name` VARCHAR(255) NOT NULL,
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_vendors_name` (`name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `sizes` (
	`id`   INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name` VARCHAR(50) NOT NULL,
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_sizes_name` (`name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `colors` (
	`id`   INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name` VARCHAR(50) NOT NULL,
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_colors_name` (`name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `tags` (
	`id`   INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name` VARCHAR(50) NOT NULL,
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_tags_name` (`name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `shipping_methods` (
	`id`    INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name`  VARCHAR(255) NOT NULL,
	`price` DECIMAL(10,2) NOT NULL DEFAULT 0,
	PRIMARY KEY (`id`),
	CONSTRAINT `chk_shipping_price` CHECK (`price` >= 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `payment_types` (
	`id`   INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name` VARCHAR(255) NOT NULL,
	PRIMARY KEY (`id`)
) ENGINE=InnoDB;

-- ---------- Products ----------

CREATE TABLE IF NOT EXISTS `products` (
	`id`               INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`name`             VARCHAR(255) NOT NULL,
	`description`      TEXT,
	`price`            DECIMAL(10,2) NOT NULL,            -- price without VAT
	`discount_percent` DECIMAL(5,2)  NOT NULL DEFAULT 0,  -- 0-100
	`vat_percent`      DECIMAL(5,2)  NOT NULL DEFAULT 21, -- CZ standard rate
	`stocked_amount`   INT UNSIGNED  NOT NULL DEFAULT 0,  -- UNSIGNED: an order that would oversell fails instead of going negative
	`vendor_id`        INT UNSIGNED  NULL,
	`sku`              VARCHAR(64)   NULL,
	`created_at`       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_products_sku` (`sku`),
	CONSTRAINT `fk_products_vendor` FOREIGN KEY (`vendor_id`) REFERENCES `vendors` (`id`) ON DELETE SET NULL,
	CONSTRAINT `chk_products_price` CHECK (`price` >= 0),
	CONSTRAINT `chk_products_discount` CHECK (`discount_percent` BETWEEN 0 AND 100),
	CONSTRAINT `chk_products_vat` CHECK (`vat_percent` BETWEEN 0 AND 100)
) ENGINE=InnoDB;

-- Several images per product; exactly one primary is enforced by the generated column + unique key
-- (NULL for non-primary rows, and NULLs never collide in a UNIQUE index).
CREATE TABLE IF NOT EXISTS `product_images` (
	`id`          INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`product_id`  INT UNSIGNED NOT NULL,
	`path`        VARCHAR(500) NOT NULL, -- path of the uploaded file, e.g. /uploads/products/12/abc.jpg
	`is_primary`  BOOLEAN NOT NULL DEFAULT FALSE,
	`sort_order`  INT NOT NULL DEFAULT 0,
	`primary_for_product` INT UNSIGNED AS (IF(`is_primary`, `product_id`, NULL)) STORED,
	PRIMARY KEY (`id`),
	UNIQUE KEY `uq_product_images_primary` (`primary_for_product`),
	CONSTRAINT `fk_product_images_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Product belongs to many categories.
CREATE TABLE IF NOT EXISTS `product_categories` (
	`product_id`  INT UNSIGNED NOT NULL,
	`category_id` INT UNSIGNED NOT NULL,
	PRIMARY KEY (`product_id`, `category_id`),
	KEY `ix_product_categories_category` (`category_id`), -- category filter
	CONSTRAINT `fk_pc_product`  FOREIGN KEY (`product_id`)  REFERENCES `products` (`id`)   ON DELETE CASCADE,
	CONSTRAINT `fk_pc_category` FOREIGN KEY (`category_id`) REFERENCES `categories` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `sizes_products` (
	`product_id` INT UNSIGNED NOT NULL,
	`size_id`    INT UNSIGNED NOT NULL,
	PRIMARY KEY (`product_id`, `size_id`),
	KEY `ix_sizes_products_size` (`size_id`),
	CONSTRAINT `fk_sp_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE,
	CONSTRAINT `fk_sp_size`    FOREIGN KEY (`size_id`)    REFERENCES `sizes` (`id`)    ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `colors_products` (
	`product_id` INT UNSIGNED NOT NULL,
	`color_id`   INT UNSIGNED NOT NULL,
	PRIMARY KEY (`product_id`, `color_id`),
	KEY `ix_colors_products_color` (`color_id`),
	CONSTRAINT `fk_cp_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE,
	CONSTRAINT `fk_cp_color`   FOREIGN KEY (`color_id`)   REFERENCES `colors` (`id`)   ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `tags_products` (
	`product_id` INT UNSIGNED NOT NULL,
	`tag_id`     INT UNSIGNED NOT NULL,
	PRIMARY KEY (`product_id`, `tag_id`),
	KEY `ix_tags_products_tag` (`tag_id`),
	CONSTRAINT `fk_tp_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE,
	CONSTRAINT `fk_tp_tag`     FOREIGN KEY (`tag_id`)     REFERENCES `tags` (`id`)     ON DELETE CASCADE
) ENGINE=InnoDB;

-- A review belongs to exactly one product, so it carries product_id directly (no join table needed).
CREATE TABLE IF NOT EXISTS `reviews` (
	`id`          INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`product_id`  INT UNSIGNED NOT NULL,
	`author_name` VARCHAR(255) NOT NULL,
	`message`     TEXT,
	`rating`      TINYINT UNSIGNED NOT NULL,
	`created_at`  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (`id`),
	CONSTRAINT `fk_reviews_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE,
	CONSTRAINT `chk_reviews_rating` CHECK (`rating` BETWEEN 1 AND 5)
) ENGINE=InnoDB;

-- ---------- Orders ----------

CREATE TABLE IF NOT EXISTS `addresses` (
	`id`          INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`first_name`  VARCHAR(255) NOT NULL,
	`last_name`   VARCHAR(255) NOT NULL,
	`company`     VARCHAR(255) NULL,
	`address`     VARCHAR(255) NOT NULL,
	`apartment`   VARCHAR(100) NULL, -- "Apt 4B" is not a number
	`city`        VARCHAR(255) NOT NULL,
	`country`     VARCHAR(100) NOT NULL,
	`postal_code` VARCHAR(20)  NOT NULL, -- leading zeros / letters (e.g. "110 00", "SW1A 1AA")
	PRIMARY KEY (`id`)
) ENGINE=InnoDB;

-- Guest checkout: contact + addresses live on the order. Prices are copied at order time,
-- so later product price changes don't rewrite old orders. Admin reads orders only.
CREATE TABLE IF NOT EXISTS `orders` (
	`id`                  INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`email_or_phone`      VARCHAR(255) NOT NULL,
	`shipping_method_id`  INT UNSIGNED NOT NULL,
	`payment_type_id`     INT UNSIGNED NOT NULL,
	`shipping_address_id` INT UNSIGNED NOT NULL,
	`billing_address_id`  INT UNSIGNED NOT NULL, -- same id as shipping when "same as shipping address"
	`shipping_price`      DECIMAL(10,2) NOT NULL DEFAULT 0,
	`total_price`         DECIMAL(10,2) NOT NULL, -- items incl. VAT and discount + shipping
	`status`              ENUM('new','paid','shipped','completed','cancelled') NOT NULL DEFAULT 'new',
	`created_at`          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (`id`),
	KEY `ix_orders_created_at` (`created_at`),
	CONSTRAINT `fk_orders_shipping_method`  FOREIGN KEY (`shipping_method_id`)  REFERENCES `shipping_methods` (`id`),
	CONSTRAINT `fk_orders_payment_type`     FOREIGN KEY (`payment_type_id`)     REFERENCES `payment_types` (`id`),
	CONSTRAINT `fk_orders_shipping_address` FOREIGN KEY (`shipping_address_id`) REFERENCES `addresses` (`id`),
	CONSTRAINT `fk_orders_billing_address`  FOREIGN KEY (`billing_address_id`)  REFERENCES `addresses` (`id`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `orders_products` (
	`id`               INT UNSIGNED NOT NULL AUTO_INCREMENT,
	`order_id`         INT UNSIGNED NOT NULL,
	`product_id`       INT UNSIGNED NULL, -- NULL if the product is later deleted; the snapshot columns keep the order readable
	`product_name`     VARCHAR(255) NOT NULL,
	`size`             VARCHAR(50)  NULL,
	`color`            VARCHAR(50)  NULL,
	`unit_price`       DECIMAL(10,2) NOT NULL, -- without VAT, before discount
	`discount_percent` DECIMAL(5,2)  NOT NULL DEFAULT 0,
	`vat_percent`      DECIMAL(5,2)  NOT NULL,
	`amount`           INT UNSIGNED  NOT NULL,
	PRIMARY KEY (`id`),
	CONSTRAINT `fk_op_order`   FOREIGN KEY (`order_id`)   REFERENCES `orders` (`id`)   ON DELETE CASCADE,
	CONSTRAINT `fk_op_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE SET NULL,
	CONSTRAINT `chk_op_amount` CHECK (`amount` > 0)
) ENGINE=InnoDB;

-- Checkout = one transaction, per cart line:
--   UPDATE products SET stocked_amount = stocked_amount - ? WHERE id = ? AND stocked_amount >= ?;
--   (0 rows affected -> out of stock -> ROLLBACK)
-- then INSERT addresses, orders, orders_products and COMMIT.
