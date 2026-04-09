-- MySQL dump 10.13  Distrib 8.0.45, for Win64 (x86_64)
--
-- Host: dmp-matuska-ms-d727.f.aivencloud.com    Database: defaultdb
-- ------------------------------------------------------
-- Server version	8.0.45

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
SET @MYSQLDUMP_TEMP_LOG_BIN = @@SESSION.SQL_LOG_BIN;
SET @@SESSION.SQL_LOG_BIN= 0;

--
-- GTID state at the beginning of the backup 
--

SET @@GLOBAL.GTID_PURGED=/*!80000 '+'*/ '05935871-2c3b-11f1-9d97-ba17d5ab8377:1-529,
1a7e4360-282b-11f1-8204-1ee0c72c379f:1-15,
acd1f484-1eb4-11f1-ac99-7a18d9fb137d:1-27,
d306903a-2097-11f1-a6e0-eaffc2350834:1-33';

--
-- Table structure for table `Najemce`
--

DROP TABLE IF EXISTS `Najemce`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Najemce` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Jmeno` varchar(50) NOT NULL,
  `Prijmeni` varchar(50) NOT NULL,
  `Bydliste` varchar(50) NOT NULL,
  `Telefon` varchar(50) NOT NULL,
  `Email` varchar(50) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Najemce`
--

LOCK TABLES `Najemce` WRITE;
/*!40000 ALTER TABLE `Najemce` DISABLE KEYS */;
INSERT INTO `Najemce` VALUES (8,'Jan','Novák','Ostrov','602123456','jan.novak@email.cz'),(9,'Petra','Svobodová','Hroznětín','603234567','petra.svobodova@email.cz'),(10,'Martin','Dvořák','Jáchymov','604345678','martin.dvorak@email.cz'),(11,'Lucie','Procházková','Nejdek','605456789','lucie.prochazkova@email.cz'),(12,'Tomáš','Kučera','Abertamy','606567890','tomas.kucera@email.cz'),(13,'Eva','Veselá','Merklín','607678901','eva.vesela@email.cz'),(14,'David','Horák','Pernink','608789012','david.horak@email.cz'),(15,'Kateřina','Němcová','Horní Blatná','609890123','katerina.nemcova@email.cz'),(16,'Pavel','Beneš','Stráž nad Ohří','601907234','pavel.benes@email.cz'),(17,'Michaela','Fialová','Velichov','602012345','michaela.fialova@email.cz');
/*!40000 ALTER TABLE `Najemce` ENABLE KEYS */;
UNLOCK TABLES;
SET @@SESSION.SQL_LOG_BIN = @MYSQLDUMP_TEMP_LOG_BIN;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-04-09  9:43:31
