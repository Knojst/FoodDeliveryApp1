-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: food_delivery
-- ------------------------------------------------------
-- Server version	8.0.28

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `addresses`
--

DROP TABLE IF EXISTS `addresses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `addresses` (
  `id` int NOT NULL AUTO_INCREMENT,
  `client_id` int NOT NULL,
  `city` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `street` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `house` varchar(10) COLLATE utf8mb4_unicode_ci NOT NULL,
  `apartment` varchar(10) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `is_default` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`),
  KEY `fk_addr_client` (`client_id`),
  CONSTRAINT `fk_addr_client` FOREIGN KEY (`client_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `addresses`
--

LOCK TABLES `addresses` WRITE;
/*!40000 ALTER TABLE `addresses` DISABLE KEYS */;
INSERT INTO `addresses` VALUES (1,2,'Воронеж','Мира','5','12',1),(2,3,'Воронеж','Гагарина','10','3',1),(3,4,'Воронеж','Пушкина','3','7',1),(4,5,'Воронеж','Чехова','7','1',1),(5,6,'Воронеж','Садовая','12','45',1),(6,7,'Воронеж','Лесная','4','2',1),(7,8,'Воронеж','Речная','8','9',1),(8,9,'Воронеж','Полевая','2','5',1),(9,10,'Воронеж','Горького','6','11',1),(10,11,'Воронеж','Кирова','9','8',1),(11,12,'Воронеж','Маяковского','11','14',1),(12,13,'Воронеж','Лермонтова','15','6',1);
/*!40000 ALTER TABLE `addresses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `name` (`name`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (3,'Бургеры'),(5,'Десерты'),(4,'Напитки'),(1,'Пицца'),(6,'Салаты'),(2,'Суши');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `couriers`
--

DROP TABLE IF EXISTS `couriers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `couriers` (
  `id` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `first_name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `middle_name` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `phone` varchar(30) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `couriers`
--

LOCK TABLES `couriers` WRITE;
/*!40000 ALTER TABLE `couriers` DISABLE KEYS */;
INSERT INTO `couriers` VALUES (1,'Быстров','Никита','Игоревич','+7-910-001-01-01'),(2,'Скороходов','Павел','Олегович','+7-910-002-02-02'),(3,'Доставкин','Олег','Петрович','+7-910-003-03-03'),(4,'Резвый','Артем','Сергеевич','+7-910-004-04-04');
/*!40000 ALTER TABLE `couriers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `dishes`
--

DROP TABLE IF EXISTS `dishes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `dishes` (
  `id` int NOT NULL AUTO_INCREMENT,
  `category_id` int NOT NULL,
  `name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `description` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `price` decimal(10,2) NOT NULL,
  `is_available` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id`),
  KEY `fk_dishes_category` (`category_id`),
  CONSTRAINT `fk_dishes_category` FOREIGN KEY (`category_id`) REFERENCES `categories` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `dishes`
--

LOCK TABLES `dishes` WRITE;
/*!40000 ALTER TABLE `dishes` DISABLE KEYS */;
INSERT INTO `dishes` VALUES (1,1,'Маргарита','Томатный соус, моцарелла, базилик',450.00,1),(2,1,'Пепперони','Пепперони, моцарелла, томатный соус',550.00,1),(3,1,'4 сыра','Моцарелла, пармезан, дорблю, чеддер',600.00,1),(4,1,'Гавайская','Курица, ананас, моцарелла',520.00,1),(5,2,'Филадельфия','Лосось, сливочный сыр, огурец',650.00,1),(6,2,'Калифорния','Краб, авокадо, икра тобико',580.00,1),(7,2,'Дракон','Угорь, авокадо, огурец',720.00,1),(8,3,'Чизбургер','Говядина, чеддер, соус, булочка',350.00,1),(9,3,'Биг Мак','Двойная говядина, салат, сыр',420.00,1),(10,3,'Куриный бургер','Куриная котлета, салат, майонез',300.00,1),(11,4,'Кола 0.5','Классическая кола',120.00,1),(12,4,'Сок апельсиновый','Свежевыжатый сок 0.3',180.00,1),(13,4,'Чай зеленый','Горячий чай 0.2',90.00,1),(14,5,'Чизкейк','Классический чизкейк',250.00,1),(15,5,'Тирамису','Кофе, маскарпоне, какао',280.00,1),(16,5,'Мороженое','3 шарика на выбор',150.00,1),(17,6,'Цезарь','Курица, пармезан, сухарики',320.00,1),(18,6,'Греческий','Фета, оливки, огурец, томат',300.00,1),(19,6,'Оливье','Классический оливье',250.00,1);
/*!40000 ALTER TABLE `dishes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_items`
--

DROP TABLE IF EXISTS `order_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `dish_id` int NOT NULL,
  `quantity` int NOT NULL DEFAULT '1',
  `price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_items_order` (`order_id`),
  KEY `fk_items_dish` (`dish_id`),
  CONSTRAINT `fk_items_dish` FOREIGN KEY (`dish_id`) REFERENCES `dishes` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_items_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `order_items_chk_1` CHECK ((`quantity` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_items`
--

LOCK TABLES `order_items` WRITE;
/*!40000 ALTER TABLE `order_items` DISABLE KEYS */;
INSERT INTO `order_items` VALUES (1,1,1,1,450.00),(2,1,2,1,550.00),(3,2,5,1,650.00),(4,2,14,1,250.00),(5,3,8,1,350.00),(6,3,11,1,120.00),(7,3,15,1,280.00),(8,4,3,1,600.00),(9,4,6,1,580.00),(10,5,7,1,720.00),(11,6,9,1,420.00),(12,7,3,1,600.00),(13,8,8,1,350.00),(14,9,14,1,250.00),(15,10,4,1,520.00),(16,11,1,1,450.00),(17,12,2,1,550.00),(18,12,15,1,150.00),(19,13,10,1,300.00),(20,14,7,1,720.00),(21,14,12,1,180.00),(22,14,13,1,90.00),(23,15,16,1,150.00);
/*!40000 ALTER TABLE `order_items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_number` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `client_id` int NOT NULL,
  `address_id` int NOT NULL,
  `courier_id` int DEFAULT NULL,
  `status` enum('new','cooking','delivering','delivered','cancelled') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'new',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `order_number` (`order_number`),
  KEY `fk_orders_client` (`client_id`),
  KEY `fk_orders_address` (`address_id`),
  KEY `fk_orders_courier` (`courier_id`),
  CONSTRAINT `fk_orders_address` FOREIGN KEY (`address_id`) REFERENCES `addresses` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_orders_client` FOREIGN KEY (`client_id`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_orders_courier` FOREIGN KEY (`courier_id`) REFERENCES `couriers` (`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,'ORD-2025-0001',2,1,1,'delivered','2026-11-30 00:19:21'),(2,'ORD-2025-0002',3,2,2,'delivered','2026-11-30 00:19:21'),(3,'ORD-2025-0003',4,3,3,'delivering','2026-11-30 00:19:21'),(4,'ORD-2025-0004',5,4,4,'delivering','2026-11-30 00:19:21'),(5,'ORD-2025-0005',6,5,1,'cooking','2026-11-30 00:19:21'),(6,'ORD-2025-0006',7,6,NULL,'new','2026-11-30 00:19:21'),(7,'ORD-2025-0007',8,7,NULL,'new','2026-11-30 00:19:21'),(8,'ORD-2025-0008',9,8,2,'delivered','2026-11-30 00:19:21'),(9,'ORD-2025-0009',10,9,3,'cancelled','2026-11-30 00:19:21'),(10,'ORD-2025-0010',11,10,4,'delivered','2026-11-30 00:19:21'),(11,'ORD-2025-0011',12,11,NULL,'new','2026-11-30 00:19:21'),(12,'ORD-2025-0012',2,1,1,'delivered','2026-11-30 00:19:21'),(13,'ORD-2025-0013',3,2,NULL,'cooking','2026-11-30 00:19:21'),(14,'ORD-2025-0014',4,3,2,'delivering','2026-11-30 00:19:21'),(15,'ORD-2025-0015',5,4,NULL,'new','2026-11-30 00:19:21');
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `id` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `first_name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `middle_name` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `login` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `password_hash` varchar(64) COLLATE utf8mb4_unicode_ci NOT NULL,
  `role` enum('admin','client') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'client',
  `phone_enc` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `is_blocked` tinyint(1) NOT NULL DEFAULT '0',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `login` (`login`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Администратор','Системы','Главный','admin','240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9','admin',NULL,'admin@food.ru',0,'2026-11-30 00:19:21'),(2,'Иванов','Иван','Иванович','ivanov','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-111-22-33','ivanov@mail.ru',0,'2026-11-30 00:19:21'),(3,'Петрова','Анна','Сергеевна','petrova','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-222-33-44','petrova@mail.ru',0,'2026-11-30 00:19:21'),(4,'Сидоров','Петр','Алексеевич','sidorov','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-333-44-55','sidorov@mail.ru',0,'2026-11-30 00:19:21'),(5,'Кузнецова','Ольга','Игоревна','kuznec','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-444-55-66','kuznec@mail.ru',0,'2026-11-30 00:19:21'),(6,'Смирнов','Алексей','Петрович','smirnov','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-555-66-77','smirnov@mail.ru',0,'2026-11-30 00:19:21'),(7,'Волкова','Мария','Андреевна','volkova','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-666-77-88','volkova@mail.ru',0,'2026-11-30 00:19:21'),(8,'Морозов','Дмитрий','Сергеевич','morozov','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-777-88-99','morozov@mail.ru',0,'2026-11-30 00:19:21'),(9,'Новикова','Елена','Владимировна','novikova','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-888-99-00','novikova@mail.ru',0,'2026-11-30 00:19:21'),(10,'Козлов','Сергей','Николаевич','kozlov','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-900-999-00-11','kozlov@mail.ru',0,'2026-11-30 00:19:21'),(11,'Лебедева','Ирина','Олеговна','lebedeva','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-901-100-20-30','lebedeva@mail.ru',0,'2026-11-30 00:19:21'),(12,'Орлов','Андрей','Викторович','orlov','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-901-200-30-40','orlov@mail.ru',0,'2026-11-30 00:19:21'),(13,'Федорова','Дарья','Михайловна','fedorova','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','client','+7-901-300-40-50','fedorova@mail.ru',0,'2026-11-30 00:19:21');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-30  4:37:54
