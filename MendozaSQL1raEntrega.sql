-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Versión del servidor:         10.4.32-MariaDB - mariadb.org binary distribution
-- SO del servidor:              Win64
-- HeidiSQL Versión:             12.12.0.7122
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Volcando estructura de base de datos para sistema_ventas
CREATE DATABASE IF NOT EXISTS `sistema_ventas` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */;
USE `sistema_ventas`;

-- Volcando estructura para tabla sistema_ventas.clientes
CREATE TABLE IF NOT EXISTS `clientes` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) DEFAULT NULL,
  `telefono` varchar(100) DEFAULT NULL,
  `correo` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Volcando datos para la tabla sistema_ventas.clientes: ~3 rows (aproximadamente)
INSERT INTO `clientes` (`id`, `nombre`, `telefono`, `correo`) VALUES
	(1, 'Yoongi', '134340', 'mandarinas@gmail.com'),
	(2, 'Seokjin', '4121992', 'atun@hotmail.com'),
	(3, 'Jungkook', '12345678910', 'semana@gmail.com'),
	(4, 'Salvador Emiliano', ' 1163005895', 'salvadordelfabro@gmail.com'),
	(5, 'Tony Montana', '8495027483', 'scarface@gmail.com');

-- Volcando estructura para tabla sistema_ventas.productos
CREATE TABLE IF NOT EXISTS `productos` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) DEFAULT NULL,
  `precio` decimal(20,0) DEFAULT NULL,
  `categoria` varchar(100) DEFAULT NULL,
  `stock` int(11) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Volcando datos para la tabla sistema_ventas.productos: ~2 rows (aproximadamente)
INSERT INTO `productos` (`id`, `nombre`, `precio`, `categoria`, `stock`) VALUES
	(1, 'laptop', 1500, 'tecnología', 100),
	(2, 'mouse', 26, 'tecnología', 100),
	(3, 'silla gamer', 700, 'tecnología', 100);

-- Volcando estructura para tabla sistema_ventas.ventas
CREATE TABLE IF NOT EXISTS `ventas` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_cliente` int(11) DEFAULT NULL,
  `fecha` date DEFAULT NULL,
  `total` decimal(20,6) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_ventas_cliente` (`id_cliente`),
  CONSTRAINT `fk_ventas_cliente` FOREIGN KEY (`id_cliente`) REFERENCES `clientes` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Volcando datos para la tabla sistema_ventas.ventas: ~3 rows (aproximadamente)
INSERT INTO `ventas` (`id`, `id_cliente`, `fecha`, `total`) VALUES
	(1, 3, '2025-10-30', 700.000000),
	(2, 4, '2025-11-04', 7000.000000),
	(3, 2, '2025-11-04', 1400.000000);

-- Volcando estructura para tabla sistema_ventas.venta_items
CREATE TABLE IF NOT EXISTS `venta_items` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_venta` int(11) DEFAULT NULL,
  `id_producto` int(11) DEFAULT NULL,
  `cantidad` int(11) DEFAULT NULL,
  `precio_unitario` decimal(20,6) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_venta_items_venta` (`id_venta`),
  KEY `fk_venta_items_producto` (`id_producto`),
  CONSTRAINT `fk_venta_items_producto` FOREIGN KEY (`id_producto`) REFERENCES `productos` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_venta_items_venta` FOREIGN KEY (`id_venta`) REFERENCES `ventas` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Volcando datos para la tabla sistema_ventas.venta_items: ~3 rows (aproximadamente)
INSERT INTO `venta_items` (`id`, `id_venta`, `id_producto`, `cantidad`, `precio_unitario`) VALUES
	(1, 1, 3, 1, 700.000000),
	(2, 2, 3, 10, 700.000000),
	(3, 3, 3, 2, 700.000000);

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
