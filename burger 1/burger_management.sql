-- MySQL dump 10.13  Distrib 8.0.40, for Win64 (x86_64)
--
-- Host: localhost    Database: burger_management
-- ------------------------------------------------------
-- Server version	8.0.40

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `extra_materials`
--

DROP TABLE IF EXISTS `extra_materials`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `extra_materials` (
  `idextra_materials` int NOT NULL AUTO_INCREMENT,
  `extra_materials_name` varchar(45) DEFAULT NULL,
  `extra_materials_price` int DEFAULT NULL,
  PRIMARY KEY (`idextra_materials`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `extra_materials`
--

LOCK TABLES `extra_materials` WRITE;
/*!40000 ALTER TABLE `extra_materials` DISABLE KEYS */;
INSERT INTO `extra_materials` VALUES (1,'Coke',26),(2,'Sprite',24),(3,'Fries',30),(4,'Iced Tea',45),(5,'Milkshake',45),(6,'Lemonade',30),(7,'Water',24),(8,'Coffee',20),(9,'alog alog',5),(10,'alogalog',5);
/*!40000 ALTER TABLE `extra_materials` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `menu`
--

DROP TABLE IF EXISTS `menu`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `menu` (
  `idmenu` int NOT NULL AUTO_INCREMENT,
  `menu_name` varchar(45) DEFAULT NULL,
  `menu_price` int DEFAULT NULL,
  PRIMARY KEY (`idmenu`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `menu`
--

LOCK TABLES `menu` WRITE;
/*!40000 ALTER TABLE `menu` DISABLE KEYS */;
INSERT INTO `menu` VALUES (1,'Hamburger',67),(2,'Cheese Buger',67),(3,'BBQ Bacon Burger',56),(4,'Spicy Jalapeño Burger',99),(5,'Veggie Delight',78),(6,'Mushroom Swiss Burger',100),(7,'Pancit Canton',35),(8,'siomai',4),(9,'food',2),(10,'babao',50),(11,'ches',17),(12,'tae',10);
/*!40000 ALTER TABLE `menu` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `sales`
--

DROP TABLE IF EXISTS `sales`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `sales` (
  `idsales` int NOT NULL AUTO_INCREMENT,
  `transaction` varchar(255) NOT NULL,
  PRIMARY KEY (`idsales`)
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `sales`
--

LOCK TABLES `sales` WRITE;
/*!40000 ALTER TABLE `sales` DISABLE KEYS */;
INSERT INTO `sales` VALUES (7,'Order Details:\nHamburger x1 - ₱67.00\n\n\nTotal Transaction Amount: ₱67.00'),(8,'Order Details:\nHamburger x1 - ₱67.00\n\nBBQ Bacon Burger x1 - ₱110.00\n    Sprite x0 - ₱24.00\n    Lemonade x0 - ₱30.00\n\n\nTotal Transaction Amount: ₱177.00'),(9,'Order Details:\nBBQ Bacon Burger x1 - ₱110.00\n    Sprite x0 - ₱24.00\n    Fries x0 - ₱30.00\n\n\nTotal Transaction Amount: ₱110.00'),(10,'Order Details:\nHamburger x2 - ₱190.00\n    Coke x0 - ₱26.00\n    Fries x0 - ₱30.00\n\n\nTotal Transaction Amount: ₱190.00'),(11,'Order Details:\nBBQ Bacon Burger x2 - ₱168.00\n    Coke x0 - ₱26.00\n    Fries x0 - ₱30.00\n\n\nTotal Transaction Amount: ₱168.00'),(12,'Order Details:\nCheese Buger x2 - ₱190.00\n    Coke x0 - ₱26.00\n    Fries x0 - ₱30.00\n\n\nTotal Transaction Amount: ₱190.00'),(13,'Order Details:\n\nTotal Transaction Amount: ₱0.00'),(14,'Order Details:\nHamburger x2 - ₱160.00\n    Coke x1 - ₱26.00\n\nHamburger x2 - ₱190.00\n    Coke x1 - ₱26.00\n    Lemonade x1 - ₱30.00\n\n\nTotal Transaction Amount: ₱350.00'),(15,'Order Details:\n\nTotal Transaction Amount: ₱0.00'),(16,'Order Details:\n\nTotal Transaction Amount: ₱0.00'),(17,'Order Details:\nHamburger x2 - ₱285.00\n    Coke x1 - ₱26.00\n    Fries x1 - ₱30.00\n    Iced Tea x1 - ₱45.00\n    Lemonade x1 - ₱30.00\n    Coffee x1 - ₱20.00\n\n\nTotal Transaction Amount: ₱285.00'),(18,'Order Details:\nSpicy Jalapeño Burger x5 - ₱545.00\n    Coke x1 - ₱26.00\n    Sprite x1 - ₱24.00\n\n\nTotal Transaction Amount: ₱545.00'),(19,'Order Details:\n\nTotal Transaction Amount: ₱0.00'),(20,'Order Details:\n\nTotal Transaction Amount: ₱0.00'),(21,'Order Details:\nSpicy Jalapeño Burger x2 - ₱299.00\n    Coke x1 - ₱26.00\n    Milkshake x1 - ₱45.00\n    Lemonade x1 - ₱30.00\n\n\nTotal Transaction Amount: ₱299.00'),(22,'Order Details:\nBBQ Bacon Burger x1 - ₱56.00\n\n\nTotal Transaction Amount: ₱56.00'),(23,'Order Details:\nVeggie Delight x1 - ₱78.00\n\n\nTotal Transaction Amount: ₱78.00'),(24,'Order Details:\nCheese Buger x2 - ₱179.00\n    Milkshake x1 - ₱45.00\n\nMushroom Swiss Burger x1 - ₱175.00\n    Fries x1 - ₱30.00\n    Milkshake x1 - ₱45.00\n\n\nTotal Transaction Amount: ₱354.00'),(25,'Order Details:\nHamburger x2 - ₱184.00\n    Coke x1 - ₱26.00\n    Sprite x1 - ₱24.00\n\nSpicy Jalapeño Burger x2 - ₱293.00\n    Coke x1 - ₱26.00\n    Sprite x1 - ₱24.00\n    Milkshake x1 - ₱45.00\n\n\nTotal Transaction Amount: ₱477.00'),(26,'Order Details:\n\nTotal Transaction Amount: ₱0.00'),(27,'Order Details:\n\nTotal Transaction Amount: ₱0.00'),(28,'Order Details:\nSpicy Jalapeño Burger x1 - ₱129.00\n    Lemonade x1 - ₱30.00\n\n\nTotal Transaction Amount: ₱129.00'),(29,'Order Details:\nVeggie Delight x2 - ₱227.00\n    Coke x1 - ₱26.00\n    Milkshake x1 - ₱45.00\n\n\nTotal Transaction Amount: ₱227.00'),(30,'Order Details:\nMushroom Swiss Burger x1 - ₱100.00\n\n\nTotal Transaction Amount: ₱100.00'),(31,'Order Details:\ntae x5 - ₱50.00\n\n\nTotal Transaction Amount: ₱50.00');
/*!40000 ALTER TABLE `sales` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `user`
--

DROP TABLE IF EXISTS `user`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `user` (
  `idadmin` int NOT NULL AUTO_INCREMENT,
  `email` varchar(45) DEFAULT NULL,
  `username` varchar(45) DEFAULT NULL,
  `password` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idadmin`)
) ENGINE=InnoDB AUTO_INCREMENT=15 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `user`
--

LOCK TABLES `user` WRITE;
/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user` VALUES (1,'admin@gmail.com','adminuser','adminpass'),(3,'jayjeminoababon@gmail.com','jayuser','jaypass'),(4,'justinagguirre@gmail.com','justinuseradmin','justinpassadmin'),(5,'zacthegreat@gmail.com','zac123','zacpass123'),(6,'kianVillaluz@gmail.com','nakedkian123','nakedgood123'),(7,'aguirre@gmail.com','aguirre123','aguirre123'),(8,'cuteZ@gmal.com','cuteko','Password12345'),(9,'cute@gmail.com','cuteko1','123456789'),(10,'ey@gmail.com','rhadskapa','rhadskapa'),(11,'junas.007','torres','12345'),(12,'dael','dael123','dael123'),(13,'jamboy@gmail.com','babao','12345'),(14,'chrismyr','dael69','12345');
/*!40000 ALTER TABLE `user` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-06-19  8:33:20
