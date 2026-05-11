-- MySQL dump for LU2_software_testen
-- MMA v0.9
-- ------------------------------------------------------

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
-- Table structure for table `dosageforms`
--

DROP TABLE IF EXISTS `dosageforms`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `dosageforms` (
  `DosageFormID` int(11) NOT NULL AUTO_INCREMENT,
  `Name` varchar(50) NOT NULL,
  PRIMARY KEY (`DosageFormID`),
  UNIQUE KEY `Name` (`Name`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `dosageforms`
--

LOCK TABLES `dosageforms` WRITE;
/*!40000 ALTER TABLE `dosageforms` DISABLE KEYS */;
INSERT INTO `dosageforms` VALUES (2,'Capsule'),(3,'Injectie'),(1,'Tablet'),(4,'Zalf');
/*!40000 ALTER TABLE `dosageforms` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `medicines`
--

DROP TABLE IF EXISTS `medicines`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `medicines` (
  `MedicineID` int(11) NOT NULL AUTO_INCREMENT,
  `TradeName` longtext NOT NULL,
  `ActiveSubstances` longtext NOT NULL,
  `DosageForm` int(11) DEFAULT NULL,
  `StockStatus` int(11) DEFAULT NULL,
  `Strength` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`MedicineID`),
  KEY `FK_Medicines_DosageForms` (`DosageForm`),
  KEY `FK_Medicines_StockStatus` (`StockStatus`),
  CONSTRAINT `FK_Medicines_DosageForms` FOREIGN KEY (`DosageForm`) REFERENCES `dosageforms` (`DosageFormID`),
  CONSTRAINT `FK_Medicines_StockStatus` FOREIGN KEY (`StockStatus`) REFERENCES `stockstatus` (`StockStatusID`)
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `medicines`
--

LOCK TABLES `medicines` WRITE;
/*!40000 ALTER TABLE `medicines` DISABLE KEYS */;
INSERT INTO `medicines` VALUES (1,'Panadol','Paracetamol',1,1,'500mg'),(2,'Ibuprofen','Ibuprofen',1,1,'200mg'),(3,'Amoxicillin','Amoxicillin',2,1,'500mg'),(4,'Ciprofloxacin','Ciprofloxacin',1,1,'250mg'),(5,'Lisinopril','Lisinopril',1,1,'10mg'),(6,'Metformin','Metformin Hydrochloride',1,1,'850mg'),(7,'Omeprazole','Omeprazole',2,1,'20mg'),(8,'Simvastatin','Simvastatin',1,1,'40mg'),(9,'Prednisone','Prednisone',1,1,'5mg'),(10,'Levothyroxine','Levothyroxine Sodium',1,1,'100mcg'),(11,'Ventolin','Salbutamol',3,1,'100mcg/dose'),(12,'Crestor','Rosuvastatin',1,1,'10mg'),(13,'Zithromax','Azithromycin',2,1,'250mg'),(14,'Norvasc','Amlodipine',1,1,'5mg'),(15,'Voltaren','Diclofenac',4,1,'1%'),(16,'Benadryl','Diphenhydramine',2,1,'25mg'),(17,'Xanax','Alprazolam',1,1,'0.5mg'),(18,'Synthroid','Levothyroxine',1,1,'50mcg'),(19,'Cozaar','Losartan Potassium',1,1,'50mg'),(20,'Zoloft','Sertraline',1,1,'50mg');
/*!40000 ALTER TABLE `medicines` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `prescription_medicines`
--

DROP TABLE IF EXISTS `prescription_medicines`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `prescription_medicines` (
  `prescriptionID` int(11) NOT NULL,
  `medicineID` int(11) NOT NULL,
  `quantity` int(11) DEFAULT NULL,
  `instructions` text DEFAULT NULL,
  PRIMARY KEY (`prescriptionID`,`medicineID`),
  KEY `medicineID` (`medicineID`),
  CONSTRAINT `prescription_medicines_ibfk_1` FOREIGN KEY (`prescriptionID`) REFERENCES `prescriptions` (`id`),
  CONSTRAINT `prescription_medicines_ibfk_2` FOREIGN KEY (`medicineID`) REFERENCES `medicines` (`MedicineID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `prescription_medicines`
--

LOCK TABLES `prescription_medicines` WRITE;
/*!40000 ALTER TABLE `prescription_medicines` DISABLE KEYS */;
/*!40000 ALTER TABLE `prescription_medicines` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `prescriptions`
--

DROP TABLE IF EXISTS `prescriptions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `prescriptions` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `patientID` int(11) NOT NULL,
  `prescriberID` int(11) NOT NULL,
  `prescription_date` date NOT NULL,
  `prescription_start_date` date DEFAULT NULL,
  `prescription_end_date` date DEFAULT NULL,
  `description` varchar(500) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `patientID` (`patientID`),
  KEY `prescriberID` (`prescriberID`),
  CONSTRAINT `prescriptions_ibfk_1` FOREIGN KEY (`patientID`) REFERENCES `users` (`UserID`),
  CONSTRAINT `prescriptions_ibfk_2` FOREIGN KEY (`prescriberID`) REFERENCES `users` (`UserID`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `prescriptions`
--

LOCK TABLES `prescriptions` WRITE;
/*!40000 ALTER TABLE `prescriptions` DISABLE KEYS */;
/*!40000 ALTER TABLE `prescriptions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `stockstatus`
--

DROP TABLE IF EXISTS `stockstatus`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `stockstatus` (
  `StockStatusID` int(11) NOT NULL AUTO_INCREMENT,
  `Name` varchar(50) NOT NULL,
  PRIMARY KEY (`StockStatusID`),
  UNIQUE KEY `Name` (`Name`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `stockstatus`
--

LOCK TABLES `stockstatus` WRITE;
/*!40000 ALTER TABLE `stockstatus` DISABLE KEYS */;
INSERT INTO `stockstatus` VALUES (2,'Gelimiteerd'),(3,'Niet beschikbaar'),(1,'Op voorraad');
/*!40000 ALTER TABLE `stockstatus` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `userroles`
--

DROP TABLE IF EXISTS `userroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `userroles` (
  `UserRoleID` int(11) NOT NULL,
  `UserRole` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`UserRoleID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `userroles`
--

LOCK TABLES `userroles` WRITE;
/*!40000 ALTER TABLE `userroles` DISABLE KEYS */;
INSERT INTO `userroles` VALUES (1,'apothecary'),(2,'administrator'),(3,'healthInsurer'),(4,'patient'),(5,'generalPractitioner'),(6,'specialist');
/*!40000 ALTER TABLE `userroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `UserID` int(11) NOT NULL AUTO_INCREMENT,
  `Username` varchar(100) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `Email` varchar(255) NOT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `LastLogin` datetime DEFAULT NULL,
  `UserRoleID` int(11) NOT NULL,
  `phonenumber` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`UserID`),
  UNIQUE KEY `Username` (`Username`),
  UNIQUE KEY `Email` (`Email`),
  KEY `FK_Users_UserRoles` (`UserRoleID`),
  CONSTRAINT `FK_Users_UserRoles` FOREIGN KEY (`UserRoleID`) REFERENCES `userroles` (`UserRoleID`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (6,'admin','JfQ7FIatlaE5jj7rPYO8QBABX8yb7bNbQy4AKY1QIfc=','admin@admin.com','2025-09-23 18:04:41',NULL,2,'0612345678');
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

-- Dump completed on 2025-09-24 20:16:54
