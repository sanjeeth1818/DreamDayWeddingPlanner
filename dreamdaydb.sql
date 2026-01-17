-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 25, 2025 at 12:17 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `dreamdaydb`
--

-- --------------------------------------------------------

--
-- Table structure for table `aspnetroleclaims`
--

CREATE TABLE `aspnetroleclaims` (
  `Id` int(11) NOT NULL,
  `RoleId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetroles`
--

CREATE TABLE `aspnetroles` (
  `Id` varchar(255) NOT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetroles`
--

INSERT INTO `aspnetroles` (`Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`) VALUES
('0e6c1b01-2be3-4bcc-85d1-900ad971a407', 'Admin', 'ADMIN', NULL),
('4f927368-bcc5-41ce-b481-4b49fbd9355f', 'Vendor', 'VENDOR', NULL),
('96d3cdd0-a60c-4187-926d-d8ab4c1de7d6', 'Planner', 'PLANNER', NULL),
('fb7262f9-84f9-4a67-9ddf-eaf6f5aae3bd', 'Couple', 'COUPLE', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserclaims`
--

CREATE TABLE `aspnetuserclaims` (
  `Id` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserlogins`
--

CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(255) NOT NULL,
  `ProviderKey` varchar(255) NOT NULL,
  `ProviderDisplayName` longtext DEFAULT NULL,
  `UserId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserroles`
--

CREATE TABLE `aspnetuserroles` (
  `UserId` varchar(255) NOT NULL,
  `RoleId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetuserroles`
--

INSERT INTO `aspnetuserroles` (`UserId`, `RoleId`) VALUES
('00f858d8-a445-4fac-aae0-1e35f4c75fcf', 'fb7262f9-84f9-4a67-9ddf-eaf6f5aae3bd'),
('2d798a78-ef00-467d-a666-ca416a603e7c', '96d3cdd0-a60c-4187-926d-d8ab4c1de7d6'),
('5431541e-3ea6-4d43-945e-c2431db698b2', 'fb7262f9-84f9-4a67-9ddf-eaf6f5aae3bd'),
('5f0be80b-0a08-47bf-b8ba-8eb0e4cde7e6', '96d3cdd0-a60c-4187-926d-d8ab4c1de7d6'),
('60359cc0-9735-49ba-af40-ada81c11b7e8', 'fb7262f9-84f9-4a67-9ddf-eaf6f5aae3bd'),
('65059825-11ba-4b03-8e7c-c06a6f03097d', '96d3cdd0-a60c-4187-926d-d8ab4c1de7d6'),
('7beff6bb-de01-48db-8dd9-94d646234f7c', 'fb7262f9-84f9-4a67-9ddf-eaf6f5aae3bd'),
('80f41ec2-8901-4419-9abe-1e259c7141b9', '4f927368-bcc5-41ce-b481-4b49fbd9355f'),
('a3149e89-9e96-4694-9d7b-1d84c2b8de30', 'fb7262f9-84f9-4a67-9ddf-eaf6f5aae3bd'),
('a8944f6c-5d3f-4a1b-8e26-55f7656658d0', '0e6c1b01-2be3-4bcc-85d1-900ad971a407'),
('c2f37045-10f7-4bbe-9c86-46383a942dc4', '4f927368-bcc5-41ce-b481-4b49fbd9355f');

-- --------------------------------------------------------

--
-- Table structure for table `aspnetusers`
--

CREATE TABLE `aspnetusers` (
  `Id` varchar(255) NOT NULL,
  `Role` longtext NOT NULL,
  `Name` varchar(100) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext DEFAULT NULL,
  `SecurityStamp` longtext DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL,
  `PhoneNumber` longtext DEFAULT NULL,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetusers`
--

INSERT INTO `aspnetusers` (`Id`, `Role`, `Name`, `CreatedAt`, `UpdatedAt`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`) VALUES
('00f858d8-a445-4fac-aae0-1e35f4c75fcf', 'Couple', 'Kiru', '2025-05-25 09:12:41.929965', NULL, 'kiruthika08praba@gmail.com', 'KIRUTHIKA08PRABA@GMAIL.COM', 'kiruthika08praba@gmail.com', 'KIRUTHIKA08PRABA@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEDou/50Nxd5S0K6ugosQ2jAJxjeNt8CjeePYeEfu+BiYECCse/cU05KMaieDAnqnsw==', 'GUYGCTKHIH6MJPL5LW4EPA3VBKT6XEUY', 'f0726adb-206f-46d9-a416-a229512dd36e', NULL, 0, 0, '9999-12-31 18:29:59.999999', 1, 0),
('2d798a78-ef00-467d-a666-ca416a603e7c', 'Planner', 'planner 06', '2025-05-04 16:44:27.348773', NULL, 'picsafe0@gmail.com', 'PICSAFE0@GMAIL.COM', 'picsafe0@gmail.com', 'PICSAFE0@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEAn28cFJNBLQJDOL+KaVsDOqqZgvpPdtH8MO8Ag3u+thu5KNf6sVYLTwZ2posvAbaA==', '7V66OG23T2Q74JT76MRV2INQBB7OXZAH', '966db280-aec2-4e9a-8f6a-3a82d6925cd1', NULL, 0, 0, NULL, 1, 0),
('5431541e-3ea6-4d43-945e-c2431db698b2', 'Couple', 'couple 2', '2025-05-05 08:10:27.684381', NULL, 'ujananan26@gmail.com', 'UJANANAN26@GMAIL.COM', 'ujananan26@gmail.com', 'UJANANAN26@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEJqlbajF9UmLKvV4UWHz40/WZlRC8ZUo99l+yO5NzRCqs5MljNlJrVYFnXCH9/dHnw==', 'WITH4KQT6T3S5JPSJPTG5HCOYU3D6GUB', '245dfb5a-f6cc-47b1-9ff4-06bc4446d091', NULL, 0, 0, NULL, 1, 0),
('5f0be80b-0a08-47bf-b8ba-8eb0e4cde7e6', 'Planner', 'sanjeeth', '2025-05-22 03:06:37.481606', NULL, 'devilesixteen@gmail.com', 'DEVILESIXTEEN@GMAIL.COM', 'devilesixteen@gmail.com', 'DEVILESIXTEEN@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEA0bjPeEyJmmtHQ4IgYp3j23gA3m6LNum2Oqt3Sm+/9t93b7yRAjo0K0qPYQMUD69A==', 'IQYCY26KTGLM2ZYUTARSBL7BHJMVI33T', '5d5ef86e-8db8-4ac8-a467-4888cd706f74', NULL, 0, 0, NULL, 1, 0),
('60359cc0-9735-49ba-af40-ada81c11b7e8', 'Couple', 'Sanjeeththanan', '2025-05-22 03:03:19.013505', NULL, 'sanjeeth.ruvend18@gmail.com', 'SANJEETH.RUVEND18@GMAIL.COM', 'sanjeeth.ruvend18@gmail.com', 'SANJEETH.RUVEND18@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEMcNdGMd57uksUXmTAA68VC6dhm52OkGCdvWISE+D7GR2aTufU36hQnL/DPHWwHICA==', 'GOAYGTGLMP6PQ6TPBG3KXZLHOKUNXFJY', 'c2202b66-ff41-4331-b6f4-888e8298b20e', NULL, 0, 0, NULL, 1, 0),
('65059825-11ba-4b03-8e7c-c06a6f03097d', 'Planner', 'planner 02', '2025-05-09 05:35:15.442122', NULL, 'rasakumarvivekan@gmail.com', 'RASAKUMARVIVEKAN@GMAIL.COM', 'rasakumarvivekan@gmail.com', 'RASAKUMARVIVEKAN@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEFBwf7h2thQMvr6hIaNsWP10UvtgKSLWOwUbyeA1SmgFoq3tGaIbTXg1k6y6xG5ZOQ==', 'HQYXLRAUK5BY7XFK2AISMMQHTN2S4YRT', '1ecf4c7e-1266-437d-bec5-50d37b8b1b44', NULL, 0, 0, NULL, 1, 0),
('7beff6bb-de01-48db-8dd9-94d646234f7c', 'Couple', 'Arunya', '2025-05-24 15:50:38.180198', NULL, 'kalaarunya@gmail.com', 'KALAARUNYA@GMAIL.COM', 'kalaarunya@gmail.com', 'KALAARUNYA@GMAIL.COM', 0, 'AQAAAAIAAYagAAAAEB6Cy015lJ+tIDkKC+n2BQRpIJSoB5Afe2BZmUEM5W+29zUMnq/9LLlv7yRDyY+vpQ==', 'TNMBZUZ7MRRXNHP75XHPRRNENWNOMO67', 'a86c91f4-3993-4232-bcb4-52b914c26471', NULL, 0, 0, NULL, 1, 0),
('80f41ec2-8901-4419-9abe-1e259c7141b9', 'Vendor', 'Ruvendra', '2025-05-22 03:18:13.380871', NULL, 'kpruvendra@gmail.com', 'KPRUVENDRA@GMAIL.COM', 'kpruvendra@gmail.com', 'KPRUVENDRA@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAENka02Ypte4/u/hc/y+8tENaZLgmCWYvqJ61GB0rzaJUGB+WsanzRshckPrQLxAy3w==', 'JQVN6BBAY732PK2XMUWTH5GYFVDSUVHX', '06899f5d-b483-4a65-92d6-5ef84106a985', NULL, 0, 0, NULL, 1, 0),
('a3149e89-9e96-4694-9d7b-1d84c2b8de30', 'Couple', 'Puvitharan', '2025-05-24 15:53:14.578646', NULL, 'puvitharan210@gmail.com', 'PUVITHARAN210@GMAIL.COM', 'puvitharan210@gmail.com', 'PUVITHARAN210@GMAIL.COM', 0, 'AQAAAAIAAYagAAAAEB/4eqijMljwZMrXY4yz8HGuDr4IHrCevN3IePX0W4ebC7Path28mN1NAaXaByGMJA==', 'GJS4KWNIOTFT5JXNQMUWIWFZHMGCJSFN', 'dbf1cd00-552d-4641-aebb-3f2747127de7', NULL, 0, 0, NULL, 1, 0),
('a8944f6c-5d3f-4a1b-8e26-55f7656658d0', 'Admin', 'System Admin', '2025-05-04 17:32:56.104224', NULL, 'admin@dreamday.com', 'ADMIN@DREAMDAY.COM', 'admin@dreamday.com', 'ADMIN@DREAMDAY.COM', 1, 'AQAAAAIAAYagAAAAEO/kn/V8Nvvj9zHKLUbvfJmRje8Veiq+z513pi+tjJDXaWMMa/hSt3X6Kb7aFKvUPQ==', 'TOPV6QOT76WM7XSLG6VMYOGW2OO4PR3F', '459296ad-9a51-42b4-8add-dbd1ff3589c2', NULL, 0, 0, NULL, 1, 0),
('c2f37045-10f7-4bbe-9c86-46383a942dc4', 'Vendor', 'Abi', '2025-05-22 03:08:09.025272', NULL, 'abinayaabi2277@gmail.com', 'ABINAYAABI2277@GMAIL.COM', 'abinayaabi2277@gmail.com', 'ABINAYAABI2277@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEHzIYtGP/kxmXgqeHhwBWyn7tl+H6/SnmzmVaUktWeIzDZ2gv74iNoN//ILhKj7iTQ==', 'QVLXPK6AA4BJBYVCJYOUVWGCSTZWKDVB', '941c3210-5fdf-4aa3-98af-bdfe839f40a6', NULL, 0, 0, NULL, 1, 0);

-- --------------------------------------------------------

--
-- Table structure for table `aspnetusertokens`
--

CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(255) NOT NULL,
  `LoginProvider` varchar(255) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Value` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `checklists`
--

CREATE TABLE `checklists` (
  `Id` int(11) NOT NULL,
  `Title` longtext NOT NULL,
  `Description` longtext NOT NULL,
  `IsCompleted` tinyint(1) NOT NULL,
  `DueDate` datetime(6) NOT NULL,
  `WeddingId` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  `Cost` decimal(18,2) NOT NULL DEFAULT 0.00,
  `Priority` longtext NOT NULL,
  `AssignedTo` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `checklists`
--

INSERT INTO `checklists` (`Id`, `Title`, `Description`, `IsCompleted`, `DueDate`, `WeddingId`, `CreatedAt`, `UpdatedAt`, `Cost`, `Priority`, `AssignedTo`) VALUES
(19, 'Book Venue', 'Reserve wedding venue', 0, '2025-05-30 00:00:00.000000', 10, '2025-05-22 03:30:33.341120', NULL, 45000.00, 'High', ''),
(20, 'Choose Caterer', 'Select and book catering service', 1, '2025-01-30 00:00:00.000000', 10, '2025-05-22 03:30:33.341434', NULL, 30000.00, 'High', ''),
(21, 'Book Photographer', 'Hire wedding photographer', 1, '2025-02-28 00:00:00.000000', 10, '2025-05-22 03:30:33.341435', NULL, 25000.00, 'Medium', ''),
(22, 'Send Invitations', 'Send out wedding invitations', 1, '2025-03-30 00:00:00.000000', 10, '2025-05-22 03:30:33.341435', NULL, 7000.00, 'High', ''),
(27, 'Book Venue', 'Reserve wedding venue', 0, '2024-11-30 00:00:00.000000', 12, '2025-05-25 09:13:59.105188', NULL, 0.00, 'High', ''),
(28, 'Choose Caterer', 'Select and book catering service', 0, '2025-01-31 00:00:00.000000', 12, '2025-05-25 09:13:59.105970', NULL, 0.00, 'High', ''),
(29, 'Book Photographer', 'Hire wedding photographer', 0, '2025-02-28 00:00:00.000000', 12, '2025-05-25 09:13:59.105972', NULL, 0.00, 'Medium', ''),
(30, 'Send Invitations', 'Send out wedding invitations', 0, '2025-03-31 00:00:00.000000', 12, '2025-05-25 09:13:59.105972', NULL, 0.00, 'High', ''),
(31, 'Hall ', 'Booking Hall', 0, '2025-05-28 00:00:00.000000', 10, '2025-05-25 09:15:27.367556', NULL, 75000.00, 'High', '');

-- --------------------------------------------------------

--
-- Table structure for table `guestlists`
--

CREATE TABLE `guestlists` (
  `Id` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `Email` longtext NOT NULL,
  `PhoneNumber` longtext NOT NULL,
  `NumberOfGuests` int(11) NOT NULL,
  `HasRSVPed` tinyint(1) NOT NULL,
  `DietaryRestrictions` longtext DEFAULT NULL,
  `WeddingId` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  `IsConfirmed` tinyint(1) NOT NULL DEFAULT 0,
  `MealPreference` longtext NOT NULL,
  `PlusOne` tinyint(1) NOT NULL DEFAULT 0,
  `SpecialRequirements` longtext NOT NULL,
  `TableNumber` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `guestlists`
--

INSERT INTO `guestlists` (`Id`, `Name`, `Email`, `PhoneNumber`, `NumberOfGuests`, `HasRSVPed`, `DietaryRestrictions`, `WeddingId`, `CreatedAt`, `UpdatedAt`, `IsConfirmed`, `MealPreference`, `PlusOne`, `SpecialRequirements`, `TableNumber`) VALUES
(8, 'Kanmani Tharmarajah', 'kanmani.t@gmail.com', '0765566778', 11, 0, NULL, 10, '2025-05-22 05:45:46.335745', NULL, 1, 'Non-Vegetarian', 0, '', ''),
(9, 'Pradeepan Muthulingam', 'pradeepan.m90@yahoo.com', '0702233445', 5, 0, NULL, 10, '2025-05-22 05:48:09.735090', NULL, 0, 'Vegetarian', 0, '', ''),
(10, 'Tharmini Yogarajah', 'tharmini.y@outlook.com', '0789988776', 4, 0, NULL, 10, '2025-05-22 05:48:53.009848', NULL, 1, 'Vegan', 0, '', ''),
(11, 'Arulselvi Rajendran', 'arulselvi.r@gmail.com', '0771122334', 7, 0, NULL, 10, '2025-05-22 05:58:58.729555', NULL, 1, 'Non-Vegetarian', 0, '', '');

-- --------------------------------------------------------

--
-- Table structure for table `plannerchecklists`
--

CREATE TABLE `plannerchecklists` (
  `Id` int(11) NOT NULL,
  `Title` longtext NOT NULL,
  `Description` longtext NOT NULL,
  `DueDate` datetime(6) NOT NULL,
  `Priority` longtext NOT NULL,
  `Cost` decimal(18,2) NOT NULL,
  `IsCompleted` tinyint(1) NOT NULL,
  `PlannerWeddingId` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `plannerchecklists`
--

INSERT INTO `plannerchecklists` (`Id`, `Title`, `Description`, `DueDate`, `Priority`, `Cost`, `IsCompleted`, `PlannerWeddingId`, `CreatedAt`, `UpdatedAt`) VALUES
(3, 'Vendor Meeting', 'Discuss menu options, pricing, and guest dietary preferences', '2025-05-23 00:00:00.000000', 'Medium', 0.00, 0, 4, '2025-05-22 05:04:49.645619', NULL),
(4, 'Print Invitations', 'Finalize guest list and send to printer', '2025-05-24 00:00:00.000000', 'High', 7500.00, 0, 4, '2025-05-22 05:05:31.917849', NULL),
(5, 'Makeup Artist Trial Session', 'Bride\'s trial makeup session with selected vendor', '2025-05-23 00:00:00.000000', 'Low', 2500.00, 0, 4, '2025-05-22 05:06:09.023932', NULL),
(6, 'Finalize Decoration Theme', 'Choose floral arrangements, color palette, and stage setup', '2025-05-23 00:00:00.000000', 'High', 15000.00, 0, 4, '2025-05-22 05:06:46.337990', NULL),
(7, 'Book Wedding Venue', 'Reserve a banquet hall for 150 guests, including stage setup and basic lighting.', '2025-05-26 00:00:00.000000', 'High', 150000.00, 0, 5, '2025-05-22 05:25:49.008325', NULL),
(8, 'Hire Caterer', 'Arrange catering for 100 guests, including a mix of vegetarian and non-vegetarian options.', '2025-05-28 00:00:00.000000', 'Medium', 100000.00, 0, 5, '2025-05-22 05:28:06.917241', NULL),
(9, 'Send Wedding Invitations', 'Design and send out digital and physical invitations to 100 guests.', '2025-05-30 00:00:00.000000', 'Medium', 10000.00, 0, 5, '2025-05-22 05:28:36.298604', NULL),
(10, 'Book Photographer', 'Hire a professional photographer for the wedding day.', '2025-06-01 00:00:00.000000', 'Low', 50000.00, 0, 5, '2025-05-22 05:29:09.009355', NULL),
(11, 'Arrange Decorations', 'Plan floral and lighting decorations for the venue.', '2025-06-01 00:00:00.000000', 'Low', 80000.00, 0, 5, '2025-05-22 05:29:48.170108', NULL),
(12, 'Book Hall', 'Booking Hall', '2025-05-25 00:00:00.000000', 'High', 55000.00, 0, 6, '2025-05-24 16:05:18.398577', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `plannerguestlists`
--

CREATE TABLE `plannerguestlists` (
  `Id` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `Email` longtext NOT NULL,
  `PhoneNumber` longtext NOT NULL,
  `MealPreference` longtext NOT NULL,
  `NumberOfGuests` int(11) NOT NULL,
  `IsConfirmed` tinyint(1) NOT NULL,
  `PlannerWeddingId` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `plannerguestlists`
--

INSERT INTO `plannerguestlists` (`Id`, `Name`, `Email`, `PhoneNumber`, `MealPreference`, `NumberOfGuests`, `IsConfirmed`, `PlannerWeddingId`, `CreatedAt`, `UpdatedAt`) VALUES
(3, 'Ayesha Fernando', 'ayesha.fernando@gmail.com', '0771234567', 'Vegetarian', 2, 1, 4, '2025-05-22 05:07:48.133351', NULL),
(4, 'Arulraj Shanmugam', 'arulraj.s@gmail.com', '0772345678', 'Regular', 2, 1, 4, '2025-05-22 05:09:12.536083', NULL),
(5, 'Kavitha Tharmalingam', 'kavitha.t@gmail.com', '0781234567', 'Regular', 1, 0, 4, '2025-05-22 05:09:51.429203', NULL),
(6, 'Sutharsan Arumugam', 'sutharsan.a@gmail.com', '0769876543', 'Vegan', 3, 1, 4, '2025-05-22 05:10:23.808289', NULL),
(7, 'Arulselvi Rajendran', 'arulselvi.r@gmail.com', '0771122334', 'Regular', 2, 1, 5, '2025-05-22 05:31:31.895388', NULL),
(8, 'Ketheeswaran Sivanathan', 'ketheeswaran.s@gmail.com', '0713344556', 'Regular', 1, 0, 5, '2025-05-22 05:32:16.686062', NULL),
(9, 'Tharmini Yogarajah', 'tharmini.y@outlook.com', '0789988776', 'Vegetarian', 3, 1, 5, '2025-05-22 05:32:55.783806', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `plannertimelineevents`
--

CREATE TABLE `plannertimelineevents` (
  `Id` int(11) NOT NULL,
  `Title` longtext NOT NULL,
  `Description` longtext NOT NULL,
  `DateTime` datetime(6) NOT NULL,
  `Priority` longtext NOT NULL,
  `PlannerWeddingId` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `plannertimelineevents`
--

INSERT INTO `plannertimelineevents` (`Id`, `Title`, `Description`, `DateTime`, `Priority`, `PlannerWeddingId`, `CreatedAt`, `UpdatedAt`) VALUES
(3, 'Guest Arrival & Welcome', 'Guests arrive at the venue, greeted with welcome drinks and light music to set the mood.', '2025-05-31 16:00:00.000000', 'High', 4, '2025-05-22 05:14:09.310890', NULL),
(4, 'Wedding Ceremony', 'The official wedding ceremony begins with the couple exchanging vows and', '2025-05-31 17:00:00.000000', 'High', 4, '2025-05-22 05:14:47.225188', NULL),
(5, 'Family Photos', 'Immediate family members gather for formal photographs with the couple at the outdoor garden area.', '2025-05-31 18:00:00.000000', 'Medium', 4, '2025-05-22 05:16:01.931093', NULL),
(6, 'Cocktail Hour', 'Guests enjoy cocktails and hors d\'oeuvres while the couple takes additional photos with the bridal party.', '2025-05-31 18:30:00.000000', 'Medium', 4, '2025-05-22 05:17:05.274694', NULL),
(7, 'Bouquet & Garter Toss', 'The bride tosses the bouquet, and the groom tosses the garter, followed by a fun photo session.', '2025-05-31 22:00:00.000000', 'Low', 4, '2025-05-22 05:17:35.403047', NULL),
(8, 'Bridal Party Preparation', 'Hair, makeup, and dress fitting for the bridal party.', '2025-06-01 11:04:00.000000', 'High', 5, '2025-05-22 05:34:35.569846', NULL),
(9, 'Welcome Dinner', 'Casual dinner to welcome guests and kick off the wedding festivities.', '2025-06-02 19:00:00.000000', 'High', 5, '2025-05-22 05:35:32.643607', NULL),
(10, 'Wedding Ceremony', 'The main wedding ceremony.', '2025-06-02 15:00:00.000000', 'High', 5, '2025-05-22 05:36:25.869261', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `plannerweddings`
--

CREATE TABLE `plannerweddings` (
  `Id` int(11) NOT NULL,
  `Title` longtext NOT NULL,
  `WeddingDate` datetime(6) NOT NULL,
  `Budget` decimal(18,2) NOT NULL,
  `CoupleName` longtext NOT NULL,
  `CoupleEmail` longtext NOT NULL,
  `CouplePhone` longtext NOT NULL,
  `Venue` longtext NOT NULL,
  `GuestCount` int(11) NOT NULL,
  `Status` longtext NOT NULL,
  `PlannerId` varchar(255) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `plannerweddings`
--

INSERT INTO `plannerweddings` (`Id`, `Title`, `WeddingDate`, `Budget`, `CoupleName`, `CoupleEmail`, `CouplePhone`, `Venue`, `GuestCount`, `Status`, `PlannerId`, `CreatedAt`, `UpdatedAt`) VALUES
(4, 'Anu Wedding', '2025-05-31 00:00:00.000000', 50000.00, 'Anu & Sana', 'anu@gmail.com', '0771467750', 'Colombo', 300, 'Active', '5f0be80b-0a08-47bf-b8ba-8eb0e4cde7e6', '2025-05-22 05:03:07.831911', NULL),
(5, 'Nilakshan & Shangeetha Wedding', '2025-06-02 00:00:00.000000', 500000.00, 'Nilakshan & Shangeetha', 'nilaks@gmail.com', '0767824698', 'Jaffna', 250, 'Active', '5f0be80b-0a08-47bf-b8ba-8eb0e4cde7e6', '2025-05-22 05:23:02.995094', NULL),
(6, 'Puvi & Sathu Wedding', '2025-08-03 00:00:00.000000', 1000000.00, 'Puvitharan & Sathu', 'Puvitharan@gmail.com', '0764266067', 'Galle', 500, 'Active', '5f0be80b-0a08-47bf-b8ba-8eb0e4cde7e6', '2025-05-24 16:04:20.247154', '2025-05-24 16:04:37.431578');

-- --------------------------------------------------------

--
-- Table structure for table `serviceattributes`
--

CREATE TABLE `serviceattributes` (
  `Id` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `Value` longtext NOT NULL,
  `ServiceId` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `serviceattributes`
--

INSERT INTO `serviceattributes` (`Id`, `Name`, `Value`, `ServiceId`) VALUES
(7, 'Capacity', '300 Guests', 5),
(8, 'Air Conditioning', 'Yes', 5),
(9, 'Parking', '50 Vehicles', 5),
(10, 'Lighting', 'Decorative + Stage', 5),
(11, 'Cuisine ', 'Sri Lankan, Indian, Western', 6),
(12, 'Number of Dishes', '30', 6),
(13, 'Staff Included', 'Waiters + Servers', 6),
(14, 'Serving Style', 'Buffet', 6),
(19, 'Coverage ', 'Full Day', 7),
(20, 'Format ', 'Digital + Album', 7),
(21, 'Drone Shots', 'Yes', 7),
(22, 'Delivery Time', '2 Weeks', 7),
(23, 'Capacity ', '500 Guests', 8),
(24, 'Air Conditioning', 'Central', 8),
(25, 'Stage Lighting', 'Dynamic LED', 8),
(26, 'Parking', '100 Vehicles', 8),
(27, 'Cuisine Type', 'Indian, Italian, Chinese', 9),
(28, 'Max Plates', '200', 9),
(29, 'Vegetarian Options', 'Yes', 9),
(30, 'Live Counters', 'Available', 9),
(31, 'Hours Covered', '10 Hours', 10),
(32, 'Photo Album', 'Leather-bound, 100 photos', 10),
(33, 'Drone Coverage', 'Included', 10),
(34, 'Delivery Time', 'Within 10 Days', 10),
(43, 'Theme Options', 'Floral, Rustic, Royal', 11),
(44, 'Stage Decor', 'Stage Decor', 11),
(45, 'Entry Arch', 'Customizable', 11),
(46, 'Flower Types', 'Roses, Orchids, Lilies', 11),
(47, 'video cam ', '2', 12);

-- --------------------------------------------------------

--
-- Table structure for table `services`
--

CREATE TABLE `services` (
  `Id` int(11) NOT NULL,
  `Type` longtext NOT NULL,
  `Name` longtext NOT NULL,
  `Price` decimal(18,2) NOT NULL,
  `IsAvailable` tinyint(1) NOT NULL,
  `VendorId` varchar(255) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `services`
--

INSERT INTO `services` (`Id`, `Type`, `Name`, `Price`, `IsAvailable`, `VendorId`, `CreatedAt`, `UpdatedAt`) VALUES
(5, 'Hall', 'Premium Wedding Hall', 75000.00, 1, 'c2f37045-10f7-4bbe-9c86-46383a942dc4', '2025-05-22 03:10:45.796885', NULL),
(6, 'Catering', 'Royal Feast Catering', 12000.00, 1, 'c2f37045-10f7-4bbe-9c86-46383a942dc4', '2025-05-22 03:13:26.191594', NULL),
(7, 'Photographer', 'Memories Captured', 45000.00, 1, 'c2f37045-10f7-4bbe-9c86-46383a942dc4', '2025-05-22 03:15:28.736229', NULL),
(8, 'Hall', 'Royal Grand Ballroom', 120000.00, 1, '80f41ec2-8901-4419-9abe-1e259c7141b9', '2025-05-22 03:20:51.050733', NULL),
(9, 'Catering', 'Gourmet Gold Catering', 35000.00, 1, '80f41ec2-8901-4419-9abe-1e259c7141b9', '2025-05-22 03:22:20.755582', NULL),
(10, 'Photographer', 'Cinematic Wedding Moments', 62000.00, 1, '80f41ec2-8901-4419-9abe-1e259c7141b9', '2025-05-22 03:24:31.968898', NULL),
(11, 'Decorator', 'Blossom Decor Experts', 18000.00, 1, '80f41ec2-8901-4419-9abe-1e259c7141b9', '2025-05-22 03:26:01.625531', NULL),
(12, 'Photography', 'Abi', 25000.00, 1, 'c2f37045-10f7-4bbe-9c86-46383a942dc4', '2025-05-25 09:18:13.715379', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `timelineevents`
--

CREATE TABLE `timelineevents` (
  `Id` int(11) NOT NULL,
  `Title` varchar(100) NOT NULL,
  `Description` varchar(500) NOT NULL,
  `DateTime` datetime(6) NOT NULL,
  `Priority` varchar(20) NOT NULL,
  `WeddingId` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `timelineevents`
--

INSERT INTO `timelineevents` (`Id`, `Title`, `Description`, `DateTime`, `Priority`, `WeddingId`, `CreatedAt`, `UpdatedAt`) VALUES
(2, 'Welcome Dinner for Out-of-Town Guests', 'A casual dinner to welcome out-of-town guests, featuring local cuisine and a chance to mingle.', '2025-05-28 18:00:00.000000', 'Medium', 10, '2025-05-22 05:53:34.366085', NULL),
(3, 'Mehndi Ceremony', 'Traditional henna application for the bride and guests, with music and light refreshments.', '2025-05-28 14:00:00.000000', 'High', 10, '2025-05-22 05:55:23.172244', NULL),
(4, 'Rehearsal and Family Gathering', 'A walkthrough of the ceremony with the wedding party, followed by a family gathering and dinner.', '2025-05-29 16:30:00.000000', 'High', 10, '2025-05-22 05:55:54.070420', NULL),
(5, 'Bridal Preparations', 'Hair, makeup, and dressing for the bride and bridal party.', '2025-05-30 08:30:00.000000', 'High', 10, '2025-05-22 05:56:49.158386', NULL),
(6, 'Guest Arrival and Welcome', 'Guests arrive at the venue, greeted with refreshments and music.', '2025-05-30 10:30:00.000000', 'Medium', 10, '2025-05-22 05:57:23.988228', NULL),
(7, 'Wedding Ceremony', 'The official wedding ceremony, including vows, ring exchange, and cultural rituals.', '2025-05-30 11:00:00.000000', 'High', 10, '2025-05-22 05:57:56.669229', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `weddings`
--

CREATE TABLE `weddings` (
  `Id` int(11) NOT NULL,
  `Title` longtext NOT NULL,
  `WeddingDate` datetime(6) NOT NULL,
  `Budget` decimal(18,2) NOT NULL,
  `CoupleId` varchar(255) NOT NULL,
  `PlannerId` varchar(255) DEFAULT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) DEFAULT NULL,
  `GuestCount` int(11) NOT NULL DEFAULT 0,
  `Status` longtext NOT NULL,
  `Venue` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `weddings`
--

INSERT INTO `weddings` (`Id`, `Title`, `WeddingDate`, `Budget`, `CoupleId`, `PlannerId`, `CreatedAt`, `UpdatedAt`, `GuestCount`, `Status`, `Venue`) VALUES
(10, 'Ajith & Shalini Wedding', '2025-05-30 00:00:00.000000', 200000.00, '60359cc0-9735-49ba-af40-ada81c11b7e8', NULL, '2025-05-22 03:30:33.319725', NULL, 250, 'Active', 'Jaffna'),
(12, 'Vijay & Sangeetha', '2025-05-31 00:00:00.000000', 500000.00, '00f858d8-a445-4fac-aae0-1e35f4c75fcf', NULL, '2025-05-25 09:13:58.981700', NULL, 500, 'Active', 'Galle');

-- --------------------------------------------------------

--
-- Table structure for table `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20250504131727_InitialCreate', '8.0.2'),
('20250504150326_bl', '8.0.2'),
('20250504162040_bldd', '8.0.2'),
('20250505041245_blf', '8.0.2'),
('20250505045756_blfddf', '8.0.2'),
('20250505070009_blfdddd', '8.0.2'),
('20250505071637_dd', '8.0.2'),
('20250505081320_ssss', '8.0.2'),
('20250505082023_sssssssdsadasd', '8.0.2'),
('20250509042709_AddTimelineEvents', '8.0.2'),
('20250509043153_AddTimelineE', '8.0.2'),
('20250509044738_AddPlann', '8.0.2'),
('20250509045056_AddPlannerWeddingModels', '8.0.2');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`);

--
-- Indexes for table `aspnetroles`
--
ALTER TABLE `aspnetroles`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `RoleNameIndex` (`NormalizedName`);

--
-- Indexes for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetUserClaims_UserId` (`UserId`);

--
-- Indexes for table `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD PRIMARY KEY (`LoginProvider`,`ProviderKey`),
  ADD KEY `IX_AspNetUserLogins_UserId` (`UserId`);

--
-- Indexes for table `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD PRIMARY KEY (`UserId`,`RoleId`),
  ADD KEY `IX_AspNetUserRoles_RoleId` (`RoleId`);

--
-- Indexes for table `aspnetusers`
--
ALTER TABLE `aspnetusers`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
  ADD KEY `EmailIndex` (`NormalizedEmail`);

--
-- Indexes for table `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD PRIMARY KEY (`UserId`,`LoginProvider`,`Name`);

--
-- Indexes for table `checklists`
--
ALTER TABLE `checklists`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Checklists_WeddingId` (`WeddingId`);

--
-- Indexes for table `guestlists`
--
ALTER TABLE `guestlists`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_GuestLists_WeddingId` (`WeddingId`);

--
-- Indexes for table `plannerchecklists`
--
ALTER TABLE `plannerchecklists`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_PlannerChecklists_PlannerWeddingId` (`PlannerWeddingId`);

--
-- Indexes for table `plannerguestlists`
--
ALTER TABLE `plannerguestlists`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_PlannerGuestLists_PlannerWeddingId` (`PlannerWeddingId`);

--
-- Indexes for table `plannertimelineevents`
--
ALTER TABLE `plannertimelineevents`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_PlannerTimelineEvents_PlannerWeddingId` (`PlannerWeddingId`);

--
-- Indexes for table `plannerweddings`
--
ALTER TABLE `plannerweddings`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_PlannerWeddings_PlannerId` (`PlannerId`);

--
-- Indexes for table `serviceattributes`
--
ALTER TABLE `serviceattributes`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_ServiceAttributes_ServiceId` (`ServiceId`);

--
-- Indexes for table `services`
--
ALTER TABLE `services`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Services_VendorId` (`VendorId`);

--
-- Indexes for table `timelineevents`
--
ALTER TABLE `timelineevents`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_TimelineEvents_WeddingId` (`WeddingId`);

--
-- Indexes for table `weddings`
--
ALTER TABLE `weddings`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Weddings_CoupleId` (`CoupleId`),
  ADD KEY `IX_Weddings_PlannerId` (`PlannerId`);

--
-- Indexes for table `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `checklists`
--
ALTER TABLE `checklists`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=32;

--
-- AUTO_INCREMENT for table `guestlists`
--
ALTER TABLE `guestlists`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT for table `plannerchecklists`
--
ALTER TABLE `plannerchecklists`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `plannerguestlists`
--
ALTER TABLE `plannerguestlists`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `plannertimelineevents`
--
ALTER TABLE `plannertimelineevents`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `plannerweddings`
--
ALTER TABLE `plannerweddings`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `serviceattributes`
--
ALTER TABLE `serviceattributes`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=48;

--
-- AUTO_INCREMENT for table `services`
--
ALTER TABLE `services`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `timelineevents`
--
ALTER TABLE `timelineevents`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `weddings`
--
ALTER TABLE `weddings`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `checklists`
--
ALTER TABLE `checklists`
  ADD CONSTRAINT `FK_Checklists_Weddings_WeddingId` FOREIGN KEY (`WeddingId`) REFERENCES `weddings` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `guestlists`
--
ALTER TABLE `guestlists`
  ADD CONSTRAINT `FK_GuestLists_Weddings_WeddingId` FOREIGN KEY (`WeddingId`) REFERENCES `weddings` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `plannerchecklists`
--
ALTER TABLE `plannerchecklists`
  ADD CONSTRAINT `FK_PlannerChecklists_PlannerWeddings_PlannerWeddingId` FOREIGN KEY (`PlannerWeddingId`) REFERENCES `plannerweddings` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `plannerguestlists`
--
ALTER TABLE `plannerguestlists`
  ADD CONSTRAINT `FK_PlannerGuestLists_PlannerWeddings_PlannerWeddingId` FOREIGN KEY (`PlannerWeddingId`) REFERENCES `plannerweddings` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `plannertimelineevents`
--
ALTER TABLE `plannertimelineevents`
  ADD CONSTRAINT `FK_PlannerTimelineEvents_PlannerWeddings_PlannerWeddingId` FOREIGN KEY (`PlannerWeddingId`) REFERENCES `plannerweddings` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `plannerweddings`
--
ALTER TABLE `plannerweddings`
  ADD CONSTRAINT `FK_PlannerWeddings_AspNetUsers_PlannerId` FOREIGN KEY (`PlannerId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `serviceattributes`
--
ALTER TABLE `serviceattributes`
  ADD CONSTRAINT `FK_ServiceAttributes_Services_ServiceId` FOREIGN KEY (`ServiceId`) REFERENCES `services` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `services`
--
ALTER TABLE `services`
  ADD CONSTRAINT `FK_Services_AspNetUsers_VendorId` FOREIGN KEY (`VendorId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `timelineevents`
--
ALTER TABLE `timelineevents`
  ADD CONSTRAINT `FK_TimelineEvents_Weddings_WeddingId` FOREIGN KEY (`WeddingId`) REFERENCES `weddings` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `weddings`
--
ALTER TABLE `weddings`
  ADD CONSTRAINT `FK_Weddings_AspNetUsers_CoupleId` FOREIGN KEY (`CoupleId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_Weddings_AspNetUsers_PlannerId` FOREIGN KEY (`PlannerId`) REFERENCES `aspnetusers` (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
