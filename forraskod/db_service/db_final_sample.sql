-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1:3306
-- Létrehozás ideje: 2026. Nov 21. 20:32
-- Kiszolgáló verziója: 8.4.7
-- PHP verzió: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `db_final_sample`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `answers`
--

DROP TABLE IF EXISTS `answers`;
CREATE TABLE IF NOT EXISTS `answers` (
  `answer_id` int NOT NULL AUTO_INCREMENT,
  `question_id` int NOT NULL,
  `answer_text` text CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `is_correct` tinyint NOT NULL DEFAULT '0',
  PRIMARY KEY (`answer_id`),
  KEY `question_id` (`question_id`)
) ENGINE=MyISAM AUTO_INCREMENT=2506 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `answers`
--

INSERT INTO `answers` (`answer_id`, `question_id`, `answer_text`, `is_correct`) VALUES
(1, 1, 'válasz1', 1),
(2, 1, 'válasz2', 0),
(3, 1, 'válasz3', 0),
(4, 1, 'válasz4', 0),
(5, 1, 'válasz5', 0);


-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `calendar`
--

DROP TABLE IF EXISTS `calendar`;
CREATE TABLE IF NOT EXISTS `calendar` (
  `id` int NOT NULL AUTO_INCREMENT,
  `title` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `description` text CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci,
  `start_time` datetime NOT NULL,
  `end_time` datetime DEFAULT NULL,
  `all_day` tinyint(1) DEFAULT '0',
  `background_color` varchar(7) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci DEFAULT '#ef4444',
  `text_color` varchar(7) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci DEFAULT '#ffffff',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `idx_calendar_range` (`start_time`,`end_time`)
) ENGINE=MyISAM AUTO_INCREMENT=36 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `calendar`
--

INSERT INTO `calendar` (`id`, `title`, `description`, `start_time`, `end_time`, `all_day`, `background_color`, `text_color`, `created_at`, `updated_at`) VALUES
(1, 'Adatbázis kezelés I.', NULL, '2026-02-07 08:00:00', '2026-02-07 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(2, 'Asztali alkalmazások fejlesztése', NULL, '2026-02-21 09:00:00', '2026-02-21 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(3, 'Asztali és mobil alkalmazások fejlesztése és tesztelése', NULL, '2026-03-07 08:00:00', '2026-03-07 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(4, 'Asztali és mobil alkalmazások fejlesztése és tesztelése', NULL, '2026-03-21 08:00:00', '2026-03-21 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(5, 'Asztali és mobil alkalmazások fejlesztése és tesztelése', NULL, '2026-03-28 08:00:00', '2026-03-28 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(6, 'Asztali alkalmazások fejlesztése', NULL, '2026-04-11 09:00:00', '2026-04-11 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(7, 'Asztali és mobil alkalmazások fejlesztése és tesztelése', NULL, '2026-04-25 08:00:00', '2026-04-25 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(8, 'Frontend programozás és tesztelés', NULL, '2026-05-08 16:00:00', '2026-05-08 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(9, 'Munkavállalói ismeretek', NULL, '2026-05-16 08:00:00', '2026-05-16 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(10, 'Frontend programozás és tesztelés', NULL, '2026-05-29 16:00:00', '2026-05-29 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(11, 'Webprogramozás', NULL, '2026-06-06 09:00:00', '2026-06-06 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(12, 'Frontend programozás és tesztelés', NULL, '2026-06-12 16:00:00', '2026-06-12 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(13, 'Webprogramozás', NULL, '2026-06-19 16:00:00', '2026-06-19 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(14, 'Webprogramozás', NULL, '2026-07-03 16:00:00', '2026-07-03 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(15, 'Webprogramozás', NULL, '2026-07-17 16:00:00', '2026-07-17 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(16, 'Szoftverfejlesztés', NULL, '2026-07-25 09:00:00', '2026-07-25 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(17, 'Backend programozás és tesztelés', NULL, '2026-07-31 16:00:00', '2026-07-31 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(18, 'Backend programozás és tesztelés', NULL, '2026-09-04 16:00:00', '2026-09-04 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(19, 'Szoftverfejlesztés', NULL, '2026-09-12 09:00:00', '2026-09-12 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(20, 'Backend programozás és tesztelés', NULL, '2026-09-25 16:00:00', '2026-09-25 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(21, 'Backend programozás és tesztelés', NULL, '2026-10-04 08:00:00', '2026-10-04 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(22, 'Backend programozás és tesztelés', NULL, '2026-10-10 09:00:00', '2026-10-10 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(23, 'Asztali alkalmazások fejlesztése', NULL, '2026-10-16 16:00:00', '2026-10-16 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(24, 'Frontend programozás és tesztelés', NULL, '2026-10-30 16:00:00', '2026-10-30 18:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(25, 'Backend programozás és tesztelés', NULL, '2026-10-30 18:00:00', '2026-10-30 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(26, 'Adatbázis kezelés II.', NULL, '2026-11-08 08:00:00', '2026-11-08 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(27, 'Asztali alkalmazások fejlesztése', NULL, '2026-11-14 09:00:00', '2026-11-14 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(28, 'Szakmai angol nyelv', NULL, '2026-11-22 08:00:00', '2026-11-22 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(29, 'IKT projektmunka II.', NULL, '2026-12-05 08:00:00', '2026-12-05 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(30, 'Webprogramozás', NULL, '2026-12-11 16:00:00', '2026-12-11 18:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(31, 'Asztali alkalmazások fejlesztése', NULL, '2026-12-11 18:00:00', '2026-12-11 20:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(32, 'IKT projektmunka II.', NULL, '2027-01-10 08:00:00', '2027-01-10 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(33, 'Asztali alkalmazások fejlesztése', NULL, '2027-01-16 09:00:00', '2027-01-16 14:00:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(34, 'IKT projektmunka II.', NULL, '2027-01-24 08:00:00', '2027-01-24 14:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23'),
(35, 'IKT projektmunka II.', NULL, '2027-01-30 09:00:00', '2027-01-30 15:30:00', 0, '#ef4444', '#ffffff', '2026-08-23 12:55:23', '2026-08-23 12:55:23');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `exam_default`
--

DROP TABLE IF EXISTS `exam_default`;
CREATE TABLE IF NOT EXISTS `exam_default` (
  `setting_key` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `setting_value` int NOT NULL,
  PRIMARY KEY (`setting_key`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `exam_default`
--

INSERT INTO `exam_default` (`setting_key`, `setting_value`) VALUES
('default_max_attempts', 7);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `exam_period`
--

DROP TABLE IF EXISTS `exam_period`;
CREATE TABLE IF NOT EXISTS `exam_period` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci DEFAULT 'Vizsgaidőszak',
  `start_date` date NOT NULL DEFAULT (curdate()),
  `end_date` date NOT NULL DEFAULT ((curdate() + interval 1 day)),
  `max_attempts` int NOT NULL DEFAULT '1',
  `valid` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `exam_period`
--

INSERT INTO `exam_period` (`id`, `name`, `start_date`, `end_date`, `max_attempts`, `valid`) VALUES
(1, 'Vizsgaidőszak', '2026-11-03', '2026-01-01', 1, 0);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `questions`
--

DROP TABLE IF EXISTS `questions`;
CREATE TABLE IF NOT EXISTS `questions` (
  `question_id` int NOT NULL AUTO_INCREMENT,
  `question_text` text CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `explain` text CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  PRIMARY KEY (`question_id`)
) ENGINE=MyISAM AUTO_INCREMENT=502 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `questions`
--

INSERT INTO `questions` (`question_id`, `question_text`, `created_at`, `explain`) VALUES
(1, 'Ez az első kérdés', '2026-10-31 20:05:20', 'Ez az első kérdés magyarázata.');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `tokens`
--

DROP TABLE IF EXISTS `tokens`;
CREATE TABLE IF NOT EXISTS `tokens` (
  `token_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `token` varchar(70) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `type` enum('login','password_reset','first_login') CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL DEFAULT 'login',
  `expires_at` datetime NOT NULL,
  `created_at` datetime NOT NULL,
  PRIMARY KEY (`token_id`),
  KEY `fk_users` (`user_id`)
) ENGINE=MyISAM AUTO_INCREMENT=99 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `tokens`
--

INSERT INTO `tokens` (`token_id`, `user_id`, `token`, `type`, `expires_at`, `created_at`) VALUES
(3, 14, 'e514e399452ce2bb97fe557a553ab819a5e2542a68a4d81c40b44927a40b71fb', 'login', '2026-10-11 21:57:10', '2026-10-11 21:27:10');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `users`
--

DROP TABLE IF EXISTS `users`;
CREATE TABLE IF NOT EXISTS `users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `first_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `username` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `email` varchar(191) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `password_hash` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
  `is_verified` tinyint(1) NOT NULL DEFAULT '0',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `deleted_user` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `email` (`email`)
) ENGINE=MyISAM AUTO_INCREMENT=29 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `users`
--

INSERT INTO `users` (`user_id`, `last_name`, `first_name`, `username`, `email`, `password_hash`, `is_verified`, `created_at`, `deleted_user`) VALUES
(1, 'Elek', 'Teszt', 'ETeszt', 'teszt.elek@teszt.com', '00ad248ab27d3053fb75bca6039798a370d41e22f37946d4407ff0699e61a6a0', 1, '2026-11-07 22:30:54', 0);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `user_answers`
--

DROP TABLE IF EXISTS `user_answers`;
CREATE TABLE IF NOT EXISTS `user_answers` (
  `id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `answer_id` int NOT NULL,
  `answered_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `valid` tinyint(1) NOT NULL,
  `exam_period_id` int DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=31 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `user_answers`
--

INSERT INTO `user_answers` (`id`, `user_id`, `answer_id`, `answered_at`, `valid`, `exam_period_id`) VALUES
(1, 1, 1, '2026-11-03 14:06:48', 1, 1),
(2, 1, 2, '2026-11-03 14:06:48', 1, 1),
(3, 1, 3, '2026-11-03 14:06:48', 1, 1),
(4, 1, 4, '2026-11-03 14:06:48', 1, 1),
(5, 1, 5, '2026-11-03 14:06:48', 1, 1);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
