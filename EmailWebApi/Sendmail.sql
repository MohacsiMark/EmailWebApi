-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Gép: mysql:3306
-- Létrehozás ideje: 2026. Dec 14. 10:06
-- Kiszolgáló verziója: 26.10.0
-- PHP verzió: 8.3.36

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `Sendmail`
--
CREATE DATABASE IF NOT EXISTS `Sendmail` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE `Sendmail`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `emails`
--

CREATE TABLE `emails` (
  `Id` char(36) COLLATE utf8mb4_hungarian_ci NOT NULL,
  `To` varchar(40) COLLATE utf8mb4_hungarian_ci DEFAULT NULL,
  `Subject` varchar(50) COLLATE utf8mb4_hungarian_ci DEFAULT NULL,
  `Body` text COLLATE utf8mb4_hungarian_ci,
  `RegTime` timestamp NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `emails`
--

INSERT INTO `emails` (`Id`, `To`, `Subject`, `Body`, `RegTime`) VALUES
('848d15c9-2209-4130-847f-42da839e4c3b', 'kissb@kkszki.hu', 'Ázsiai Herceg', 'Én kérni 500.000Ft, haza jönni Magyarország', '2026-12-14 11:03:33');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `emails`
--
ALTER TABLE `emails`
  ADD PRIMARY KEY (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
