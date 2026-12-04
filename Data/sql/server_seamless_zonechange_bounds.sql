/*
MySQL Data Transfer
Source Host: localhost
Source Database: ffxiv_server
Target Host: localhost
Target Database: ffxiv_server
Date: 8/14/2016 9:43:11 AM
*/

SET FOREIGN_KEY_CHECKS = 0;
SET autocommit = 0;

-- ----------------------------
-- Table structure for server_seamless_zonechange_bounds
-- ----------------------------
CREATE TABLE `server_seamless_zonechange_bounds` (
  `id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `regionId` int(10) unsigned NOT NULL,
  `zoneId1` int(10) unsigned NOT NULL,
  `zoneId2` int(10) unsigned NOT NULL,
  `zone1_boundingbox_x1` float NOT NULL,
  `zone1_boundingbox_y1` float NOT NULL,
  `zone1_boundingbox_x2` float NOT NULL,
  `zone1_boundingbox_y2` float NOT NULL,
  `zone2_boundingbox_x1` float NOT NULL,
  `zone2_boundingbox_x2` float NOT NULL,
  `zone2_boundingbox_y1` float NOT NULL,
  `zone2_boundingbox_y2` float NOT NULL,
  `merge_boundingbox_x1` float NOT NULL,
  `merge_boundingbox_y1` float NOT NULL,
  `merge_boundingbox_x2` float NOT NULL,
  `merge_boundingbox_y2` float NOT NULL,
  `height_min` float DEFAULT NULL,
  `height_max` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=latin1;

-- ----------------------------
-- Records 
-- ----------------------------
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('1', '103', '155', '206', '115', '-1219', '55', '-1217', '33', '95', '-1279', '-1261', '55', '-1219', '95', '-1261');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('2', '103', '155', '150', '255', '-1139', '304', '-1125', '304', '338', '-1066', '-1046', '255', '-1125', '338', '-1066');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('3', '101', '133', '230', '-457', '131', '-436', '142', '-460', '-439', '92', '100', '-454', '101', '-439', '128');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('4', '101', '133', '230', '-486', '228', '-501', '218', '-482', '-503', '255', '242', '-490', '238', '-501', '229');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('5', '101', '133', '128', '-85', '165', '-79', '185', '-51', '-47', '149', '167', '-71', '160', '-69', '174');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('6', '101', '133', '230', '-483', '200', '-496', '181', '-506', '-514', '206', '177', '-500', '198', '-505', '185');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('7', '104', '170', '209', '87', '178', '110', '189', '89', '108', '142', '150', '94', '158', '108', '167');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('8', '104', '175', '209', '-134', '84', '-95', '92', '-120', '-82', '139', '143', '-120', '125', '-96', '124');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('9', '104', '170', '175', '-70', '-47', '-47', '-17', '-117', '-108', '-43', '-28', '-99', '-43', '-86', '-28');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('10', '104', '170', '175', '-39', '-33', '-24', '-9', '22', '23', '-7', '22', '-7', '-26', '-1', '-4');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('11', '104', '175', '209', '-243', '82', '-208', '107', '-264', '-230', '138', '173', '-254', '109', '-220', '128');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('12', '104', '175', '209', '0', '173', '24', '179', '-23', '9', '204', '232', '-6', '185', '13', '201');
INSERT INTO `server_seamless_zonechange_bounds` VALUES ('13', '104', '175', '209', '-20', '99', '5', '119', '-57', '-31', '124', '145', '-41', '115', '-15', '127');

-- Field / open dungeon cave mouths, where the two navmeshes meet. height_min/height_max keep each
-- row to the mouth's height band.
INSERT INTO `server_seamless_zonechange_bounds`
    (`id`, `regionId`, `zoneId1`, `zoneId2`,
    `zone1_boundingbox_x1`, `zone1_boundingbox_y1`, `zone1_boundingbox_x2`, `zone1_boundingbox_y2`,
    `zone2_boundingbox_x1`, `zone2_boundingbox_y1`, `zone2_boundingbox_x2`, `zone2_boundingbox_y2`,
    `merge_boundingbox_x1`, `merge_boundingbox_y1`, `merge_boundingbox_x2`, `merge_boundingbox_y2`,
    `height_min`, `height_max`)
VALUES
    -- Eastern La Noscea / Cassiopeia Hollow
    (1101, 101, 130, 132,  1127, -747, 1143, -739,  1127, -731, 1143, -723,  1127, -739, 1143, -731,  0, 34),
    -- Western La Noscea / Mistbeard Cove
    (1102, 101, 129, 131,  -1752, -1451, -1736, -1443,  -1752, -1435, -1736, -1427,  -1752, -1443, -1736, -1435,  -6, 34),
    -- Upper La Noscea / U'Ghamaro Mines
    (1103, 101, 135, 137,  72, -2781, 88, -2773,  72, -2797, 88, -2789,  72, -2789, 88, -2781,  36, 68),
    -- North Shroud / The Mun-Tuy Cellars, east and west mouths
    (1104, 103, 152, 157,  -712, -1946, -696, -1938,  -712, -1962, -696, -1954,  -712, -1954, -696, -1946,  -10, 18.5),
    (1105, 103, 152, 157,  -1032, -2414, -1016, -2406,  -1032, -2398, -1016, -2390,  -1032, -2406, -1016, -2398,  -16, 3),
    -- Central Shroud / The Tam-Tara Deepcroft
    (1106, 103, 150, 158,  293, -264, 301, -248,  277, -264, 285, -248,  285, -264, 293, -248,  -24, 12),
    -- Central Thanalan / Nanawa Mines
    (1107, 104, 170, 176,  88, -1085, 104, -1077,  88, -1101, 104, -1093,  88, -1093, 104, -1085,  166, 200),
    -- Western Thanalan / Copperbell Mines
    (1108, 104, 172, 178,  -716, -104, -708, -88,  -700, -104, -692, -88,  -708, -104, -700, -88,  100, 132);

COMMIT;