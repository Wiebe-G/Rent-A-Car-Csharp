-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: Dec 01, 2026 at 07:56 AM
-- Server version: 11.6.2-MariaDB
-- PHP Version: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `rentacar`
--

-- --------------------------------------------------------

--
-- Table structure for table `beoordeling`
--

DROP TABLE IF EXISTS `beoordeling`;
CREATE TABLE IF NOT EXISTS `beoordeling` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `reservering_id` int(11) NOT NULL,
  `car_id` int(11) NOT NULL,
  `sterren` tinyint(4) NOT NULL,
  `opmerking` varchar(500) DEFAULT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uniek_beoordeling` (`reservering_id`,`car_id`),
  KEY `beoordeling_car` (`car_id`)
) ;

-- --------------------------------------------------------

--
-- Table structure for table `car`
--

DROP TABLE IF EXISTS `car`;
CREATE TABLE IF NOT EXISTS `car` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `merk` varchar(255) NOT NULL,
  `model` varchar(255) NOT NULL,
  `kenteken` varchar(255) NOT NULL,
  `type` varchar(64) NOT NULL,
  `dagprijs` int(11) NOT NULL,
  `status` varchar(255) NOT NULL DEFAULT 'beschikbaar',
  `deleted_at` datetime DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_car_kenteken` (`kenteken`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

--
-- Dumping data for table `car`
--

INSERT INTO `car` (`id`, `merk`, `model`, `kenteken`, `type`, `dagprijs`, `status`, `deleted_at`) VALUES
(1, 'Audi ', 'rs7 2', '1234-56-78', 'normaal', 150, 'verhuurd', NULL),
(2, 'bmw', 'iX', 'jts-47-p', 'suv', 125, 'beschikbaar', NULL),
(3, 'zastava', 'yugo', '123-456-987', 'subcompact', 5, 'onderhoud', NULL),
(4, 'volkswagen', 'atlas', '123-456-789', 'suv', 90, 'beschikbaar', NULL),
(5, 'test', 'test', 'test', 'test', 15, 'beschikbaar', NULL),
(6, 'test 2', 'test 2', 'test 2', 'test 2', 20, 'beschikbaar', NULL),
(7, 'test 3', 'test 3', 'test 3', 'test 3', 25, 'beschikbaar', NULL),
(8, 'test 4', 'test 4', 'test 4', 'test 4', 30, 'beschikbaar', NULL),
(9, 'merk', 'model', 'kenteken', 'ja', 50, 'beschikbaar', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `identity`
--

DROP TABLE IF EXISTS `identity`;
CREATE TABLE IF NOT EXISTS `identity` (
  `identity_id` int(11) NOT NULL AUTO_INCREMENT,
  `user_id` int(11) NOT NULL,
  `document_number` text NOT NULL,
  PRIMARY KEY (`identity_id`),
  KEY `user_id` (`user_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- --------------------------------------------------------

--
-- Table structure for table `invoice`
--

DROP TABLE IF EXISTS `invoice`;
CREATE TABLE IF NOT EXISTS `invoice` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `status` int(11) NOT NULL,
  `dagprijs_bij_boeking` int(11) NOT NULL,
  `total_price` int(11) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- --------------------------------------------------------

--
-- Table structure for table `opening_times`
--

DROP TABLE IF EXISTS `opening_times`;
CREATE TABLE IF NOT EXISTS `opening_times` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `day` varchar(8) NOT NULL,
  `open` time DEFAULT NULL,
  `close` time DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_opening_times_day` (`day`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

--
-- Dumping data for table `opening_times`
--

INSERT INTO `opening_times` (`id`, `day`, `open`, `close`) VALUES
(1, 'mon', '09:00:00', '08:57:00'),
(2, 'tue', '08:30:00', '08:57:00'),
(3, 'wed', '12:00:00', '15:30:00'),
(4, 'thu', '09:00:00', '14:25:00'),
(5, 'fri', '13:57:00', '17:00:00'),
(6, 'sat', NULL, NULL),
(7, 'sun', NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `planning`
--

DROP TABLE IF EXISTS `planning`;
CREATE TABLE IF NOT EXISTS `planning` (
  `planning_id` int(11) NOT NULL AUTO_INCREMENT,
  `employee_id` int(11) NOT NULL,
  `date` date NOT NULL,
  `starttime` time NOT NULL,
  `endtime` time NOT NULL,
  PRIMARY KEY (`planning_id`),
  KEY `employee_id` (`employee_id`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

--
-- Dumping data for table `planning`
--

INSERT INTO `planning` (`planning_id`, `employee_id`, `date`, `starttime`, `endtime`) VALUES
(1, 4, '2026-11-25', '09:00:00', '17:00:00'),
(2, 5, '2026-11-25', '09:00:00', '17:00:00'),
(3, 6, '2026-11-25', '09:00:00', '17:00:00'),
(4, 7, '2026-11-25', '09:00:00', '17:00:00'),
(5, 8, '2026-11-25', '09:00:00', '17:00:00'),
(6, 10, '2026-11-25', '09:00:00', '17:00:00'),
(7, 11, '2026-11-25', '09:00:00', '17:00:00'),
(8, 12, '2026-11-25', '09:00:00', '17:00:00'),
(9, 5, '2026-11-26', '09:00:00', '17:00:00'),
(10, 5, '2026-11-27', '09:00:00', '16:00:00'),
(11, 5, '2026-11-28', '09:00:18', '17:00:18'),
(12, 4, '2026-12-01', '08:35:17', '08:35:17');

-- --------------------------------------------------------

--
-- Table structure for table `reservering`
--

DROP TABLE IF EXISTS `reservering`;
CREATE TABLE IF NOT EXISTS `reservering` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `employee_id` int(11) DEFAULT NULL,
  `customer_id` int(11) NOT NULL,
  `invoice_id` int(11) DEFAULT NULL,
  `startdate` datetime NOT NULL,
  `enddate` datetime NOT NULL,
  `status` varchar(30) NOT NULL DEFAULT 'gepland',
  PRIMARY KEY (`id`),
  KEY `employee_id` (`employee_id`,`customer_id`,`invoice_id`),
  KEY `reservering_customer` (`customer_id`),
  KEY `reservering_invoice` (`invoice_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- --------------------------------------------------------

--
-- Table structure for table `reservering_car`
--

DROP TABLE IF EXISTS `reservering_car`;
CREATE TABLE IF NOT EXISTS `reservering_car` (
  `reservering_car_id` int(11) NOT NULL AUTO_INCREMENT,
  `reservering_id` int(11) NOT NULL,
  `car_id` int(11) NOT NULL,
  PRIMARY KEY (`reservering_car_id`),
  KEY `reservering_id` (`reservering_id`,`car_id`),
  KEY `car` (`car_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- --------------------------------------------------------

--
-- Table structure for table `role`
--

DROP TABLE IF EXISTS `role`;
CREATE TABLE IF NOT EXISTS `role` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `name` varchar(255) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

--
-- Dumping data for table `role`
--

INSERT INTO `role` (`id`, `name`) VALUES
(1, 'customer'),
(2, 'employee'),
(3, 'owner');

-- --------------------------------------------------------

--
-- Table structure for table `user`
--

DROP TABLE IF EXISTS `user`;
CREATE TABLE IF NOT EXISTS `user` (
  `user_id` int(11) NOT NULL AUTO_INCREMENT,
  `role_id` int(11) NOT NULL,
  `user_address_id` int(11) NOT NULL,
  `fname` varchar(255) NOT NULL,
  `lname` varchar(255) NOT NULL,
  `email` varchar(255) NOT NULL,
  `password` varchar(255) NOT NULL,
  `status` int(11) NOT NULL,
  `created_at` datetime(6) NOT NULL,
  `updated_at` datetime(6) NOT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `uq_user_email` (`email`),
  KEY `role_id` (`role_id`),
  KEY `user_address_id` (`user_address_id`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

--
-- Dumping data for table `user`
--

INSERT INTO `user` (`user_id`, `role_id`, `user_address_id`, `fname`, `lname`, `email`, `password`, `status`, `created_at`, `updated_at`) VALUES
(1, 1, 2, 'jan de eerste', 'klant die wij hadden', 'jan@klant.nl', '$2a$12$qYIbiBN/FldvbLZsJ0wdwuJB7WNr0XYdhKzDg02PQcZEF5wwB/2iW', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(2, 3, 3, 'jan', 'eigenaar', 'eigenaar@rentacar.nl', '$2a$12$pYA0rxjLLHvv/y2CwI3di.k1BiL/YKxMYRRoPhWqntlXIW06/k8pW', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(3, 1, 4, 'klant 2', 'de tweede', 'klant@klant.nl', '$2a$12$8QeJaDdiWbdn8vD5yhuAQOxBDknMVLYsXroJEsP2G3I0pms45BELC', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(4, 2, 5, 'jan', 'medewerker', 'j.medewerker@rentacar.nl', '$2a$12$dgTh4vSD04iCNR9T8k5bdu0NTpL30.7/VbjWJcZQv6R2GvjiI98zm', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(5, 2, 6, 'jan medewerker', 'de tweede', 'jm.medewerker@rentacar.nl', '$2a$12$mc7CWJ/vOL3hkFeGRCqEq.5EqFUXmZeqHaPs/nd0UWLgSurBPEq8q', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(6, 2, 9, 'jan', 'derde', 'jan.dm@rentacar.nl', '$2a$12$/5C5qhCcDPu4Ry4b1xeiBeqQgaXSCJy0qayYw1G7Ef9Dr5mvXczEy', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(7, 2, 10, 'jan', 'vierde medewerker', 'jan.dmv@rentacar.nl', '$2a$12$dHh3NjLT9vHrvakhQZL5JO5zomqFpRRoedKodQgTx9WGIzEhTy25G', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(8, 2, 11, 'agdas', 'agdag', 'adg', '$2a$12$9/dHwltrUc9XckC/o8SJ5ef/yv5yn8e8Dc6DcyFyZ8QgsrBtBONJS', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(9, 3, 17, 'test owner 2', 'owner 2 achternaam', 'owner2@rentacar.nl', '$2a$12$NnbJf1KYw522oFyr2fNASu6rkyp5HqRbWosczB5IqH5cCICQZXn4W', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(10, 2, 18, 'aagdaga', 'dsgasgasg', 'adsgasgasgasg', '$2a$12$ZnEHDCcuJcUL4o8nxDXuau8ouiI4L8WTgPO/XVUH9N/tJocAYpvOS', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(11, 2, 19, 'adgasgasdghsdhrahads', 'hfhdsghadsgadsgfa', 'adfgadfgadfgadfg', '$2a$12$F/GxNQtLQ75PRw5I2FyLmeYprYprV4yUXxsntJyrT.Uo6qacEAVRK', 1, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000'),
(12, 2, 20, '123456789', '123456789', 'gadsgasdgadsgasdgdasgasgadsg', '$2a$12$RKwVY34R8lMJM8uK9zp4YuAaO0zCMHPE//ZIVt2AbsvM8To0n8YU.', 0, '0001-01-01 00:00:00.000000', '0001-01-01 00:00:00.000000');

-- --------------------------------------------------------

--
-- Table structure for table `user_address`
--

DROP TABLE IF EXISTS `user_address`;
CREATE TABLE IF NOT EXISTS `user_address` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `streetname` varchar(255) NOT NULL,
  `zipcode` varchar(255) NOT NULL,
  `city` varchar(255) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

--
-- Dumping data for table `user_address`
--

INSERT INTO `user_address` (`id`, `streetname`, `zipcode`, `city`) VALUES
(2, 'straat 1', '1234 AB', 'almelo'),
(3, 'Janstraat 1', '7654', 'Almelo'),
(4, 'straat 4', '1234 AB', 'amsterdam'),
(5, 'straat 67', '1234 cd', 'amsterdam'),
(6, 'janstraat 67', '1234 AB', 'almere'),
(7, 'Utrechtstraat 67', '6767 BC', 'Utrecht'),
(8, 'utrechtstraat 420', '6767 bc', 'utrecht'),
(9, 'utrechtstraat 1', '6767 bc', 'utrecht'),
(10, 'utrechtstraat 2', '6969 xz', 'utrecht'),
(11, 'agas', 'agdasg', 'adga'),
(12, 'agdasg', 'dgasga', 'agadsg'),
(13, 'agdasg', 'dgasga', 'agadsg'),
(14, 'agdasg', 'dgasga', 'agadsg'),
(15, 'gasgas', 'gasg', 'asga'),
(16, 'gasgas', 'gasg', 'asga'),
(17, 'straat 69', '1357 HG', 'rotterdam'),
(18, 'dgasgasgaga', 'sgasgasg', 'dgasg'),
(19, 'adfgadfgfad', 'afgadgagadf', 'fadaagdfgadfgadfgad'),
(20, 'adsgasgasdgadsgasdgads', 'gasgsagasgadsg', 'gadsgasgasg');

--
-- Constraints for dumped tables
--

--
-- Constraints for table `beoordeling`
--
ALTER TABLE `beoordeling`
  ADD CONSTRAINT `beoordeling_car` FOREIGN KEY (`car_id`) REFERENCES `car` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `beoordeling_reservering` FOREIGN KEY (`reservering_id`) REFERENCES `reservering` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `identity`
--
ALTER TABLE `identity`
  ADD CONSTRAINT `user_identity` FOREIGN KEY (`user_id`) REFERENCES `user` (`user_id`) ON DELETE CASCADE;

--
-- Constraints for table `planning`
--
ALTER TABLE `planning`
  ADD CONSTRAINT `employee_planning` FOREIGN KEY (`employee_id`) REFERENCES `user` (`user_id`) ON DELETE CASCADE;

--
-- Constraints for table `reservering`
--
ALTER TABLE `reservering`
  ADD CONSTRAINT `reservering_customer` FOREIGN KEY (`customer_id`) REFERENCES `user` (`user_id`) ON DELETE CASCADE,
  ADD CONSTRAINT `reservering_employee` FOREIGN KEY (`employee_id`) REFERENCES `user` (`user_id`) ON DELETE CASCADE,
  ADD CONSTRAINT `reservering_invoice` FOREIGN KEY (`invoice_id`) REFERENCES `invoice` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `reservering_car`
--
ALTER TABLE `reservering_car`
  ADD CONSTRAINT `car` FOREIGN KEY (`car_id`) REFERENCES `car` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `reservering` FOREIGN KEY (`reservering_id`) REFERENCES `reservering` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `user`
--
ALTER TABLE `user`
  ADD CONSTRAINT `user_address` FOREIGN KEY (`user_address_id`) REFERENCES `user_address` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `user_role` FOREIGN KEY (`role_id`) REFERENCES `role` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
