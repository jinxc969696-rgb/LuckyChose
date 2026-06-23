-- ============================================================
-- 幸运智选 (LuckyChose) 数据库初始化脚本
-- MySQL 8.0
-- ============================================================

CREATE DATABASE IF NOT EXISTS luckychose
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_unicode_ci;

USE luckychose;

-- ============================================================
-- 1. 用户表
-- ============================================================
CREATE TABLE IF NOT EXISTS users (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    phone VARCHAR(20),
    avatar VARCHAR(500),
    status TINYINT NOT NULL DEFAULT 1 COMMENT '1=正常 0=禁用',
    last_login_ip VARCHAR(50),
    last_login_at DATETIME,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE INDEX idx_username (username),
    INDEX idx_status (status),
    INDEX idx_created_at (created_at DESC)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 2. 管理员表
-- ============================================================
CREATE TABLE IF NOT EXISTS admins (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'admin' COMMENT 'super_admin, admin',
    status TINYINT NOT NULL DEFAULT 1 COMMENT '1=正常 0=禁用',
    last_login_ip VARCHAR(50),
    last_login_at DATETIME,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE INDEX idx_admin_username (username),
    INDEX idx_admin_status (status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 3. 开奖数据表
-- ============================================================
CREATE TABLE IF NOT EXISTS lottery_data (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    lottery_type TINYINT NOT NULL COMMENT '1=双色球 2=大乐透',
    period VARCHAR(20) NOT NULL COMMENT '期号',
    draw_date DATE NOT NULL,
    red_1 TINYINT NOT NULL,
    red_2 TINYINT NOT NULL,
    red_3 TINYINT NOT NULL,
    red_4 TINYINT NOT NULL,
    red_5 TINYINT NOT NULL,
    red_6 TINYINT NOT NULL COMMENT '双色球红球6个/大乐透前区5个(red_6可为NULL)',
    blue_1 TINYINT NOT NULL COMMENT '双色球蓝球/大乐透后区第1个',
    blue_2 TINYINT COMMENT '双色球无此字段/大乐透后区第2个',
    sales_amount BIGINT COMMENT '销售额',
    pool_amount BIGINT COMMENT '奖池金额',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE INDEX idx_lottery_type_period (lottery_type, period),
    INDEX idx_draw_date (draw_date DESC),
    INDEX idx_lottery_type (lottery_type)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 4. 预测记录表
-- ============================================================
CREATE TABLE IF NOT EXISTS predictions (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    user_id BIGINT NOT NULL,
    lottery_type TINYINT NOT NULL COMMENT '1=双色球 2=大乐透',
    numbers JSON NOT NULL COMMENT '预测号码JSON',
    algorithm_info JSON COMMENT '算法信息JSON',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_user_id (user_id),
    INDEX idx_lottery_type (lottery_type),
    INDEX idx_created_at (created_at DESC),
    CONSTRAINT fk_predictions_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 5. 用户收藏号码表
-- ============================================================
CREATE TABLE IF NOT EXISTS user_favorites (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    user_id BIGINT NOT NULL,
    numbers JSON NOT NULL COMMENT '收藏号码JSON',
    lottery_type TINYINT NOT NULL COMMENT '1=双色球 2=大乐透',
    note VARCHAR(200),
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_user_id (user_id),
    CONSTRAINT fk_favorites_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 6. 系统配置表
-- ============================================================
CREATE TABLE IF NOT EXISTS system_configs (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    config_key VARCHAR(100) NOT NULL,
    config_value TEXT NOT NULL,
    description VARCHAR(500),
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE INDEX idx_config_key (config_key)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 7. 版本更新表
-- ============================================================
CREATE TABLE IF NOT EXISTS version_updates (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    platform TINYINT NOT NULL COMMENT '1=iOS 2=Android',
    version_name VARCHAR(20) NOT NULL COMMENT '版本名(如1.0.0)',
    version_code INT NOT NULL COMMENT '版本号',
    download_url VARCHAR(500) NOT NULL,
    file_size BIGINT COMMENT '文件大小(字节)',
    md5 VARCHAR(32) COMMENT '文件MD5',
    force_update TINYINT NOT NULL DEFAULT 0 COMMENT '0=非强制 1=强制更新',
    update_log TEXT COMMENT '更新日志',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_platform_version (platform, version_code DESC)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 8. 操作日志表
-- ============================================================
CREATE TABLE IF NOT EXISTS operation_logs (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    admin_id BIGINT COMMENT '管理员ID(可能为NULL表示系统操作)',
    action VARCHAR(50) NOT NULL COMMENT '操作类型(create/update/delete/login等)',
    target_type VARCHAR(50) COMMENT '操作对象类型',
    target_id VARCHAR(50) COMMENT '操作对象ID',
    detail TEXT COMMENT '操作详情',
    ip_address VARCHAR(50),
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_admin_id (admin_id),
    INDEX idx_action (action),
    INDEX idx_created_at (created_at DESC),
    INDEX idx_target (target_type, target_id),
    CONSTRAINT fk_logs_admin FOREIGN KEY (admin_id) REFERENCES admins(id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 9. 验证码记录表
-- ============================================================
CREATE TABLE IF NOT EXISTS captcha_records (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    captcha_key VARCHAR(64) NOT NULL COMMENT '验证码唯一标识',
    captcha_type TINYINT NOT NULL COMMENT '1=图片验证码 2=短信验证码',
    code VARCHAR(10) NOT NULL,
    expires_at DATETIME NOT NULL,
    is_used TINYINT NOT NULL DEFAULT 0 COMMENT '0=未使用 1=已使用',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE INDEX idx_captcha_key (captcha_key),
    INDEX idx_expires_at (expires_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- 种子数据
-- ============================================================

-- 默认管理员账号 (密码: admin123)
INSERT INTO admins (username, password_hash, role) VALUES
('admin', '$2a$11$Uo5TIe/niaS04tdhI7DTieDjGInJ8hq4M5ua3RSDq9zQCO8WxZLQ.', 'super_admin');

-- 默认系统配置
INSERT INTO system_configs (config_key, config_value, description) VALUES
('lottery_fetch_api_key', '', '外部彩票数据API密钥'),
('lottery_fetch_url', 'https://api.example.com/lottery', '外部彩票数据API地址'),
('prediction_blue_weight', '0.1,0.2,0.3,0.4', '蓝球预测权重(近到远)'),
('prediction_history_count', '500', '算法参考历史期数'),
('jwt_expire_hours', '72', 'JWT过期时间(小时)'),
('prediction_max_per_day', '50', '每日最大预测次数'),
('app_download_page_url', '', 'App下载页地址');

-- 样本双色球历史开奖数据 (最近30期示例)
INSERT INTO lottery_data (lottery_type, period, draw_date, red_1, red_2, red_3, red_4, red_5, red_6, blue_1, sales_amount, pool_amount) VALUES
(1, '2025070', '2025-06-18', 2, 8, 15, 22, 27, 33, 5, 352000000, 2180000000),
(1, '2025069', '2025-06-15', 5, 11, 18, 20, 25, 31, 12, 348000000, 2150000000),
(1, '2025068', '2025-06-12', 1, 9, 16, 23, 28, 32, 7, 355000000, 2120000000),
(1, '2025067', '2025-06-08', 3, 7, 14, 21, 26, 30, 9, 340000000, 2100000000),
(1, '2025066', '2025-06-05', 6, 10, 17, 24, 29, 33, 3, 362000000, 2080000000),
(1, '2025065', '2025-06-01', 4, 12, 19, 22, 27, 31, 15, 338000000, 2050000000),
(1, '2025064', '2025-05-29', 8, 13, 18, 25, 30, 32, 6, 345000000, 2030000000),
(1, '2025063', '2025-05-25', 2, 6, 11, 17, 24, 28, 11, 351000000, 2010000000),
(1, '2025062', '2025-05-22', 7, 14, 20, 23, 26, 33, 4, 347000000, 1980000000),
(1, '2025061', '2025-05-18', 1, 5, 9, 16, 22, 30, 14, 356000000, 1960000000),
(1, '2025060', '2025-05-15', 10, 15, 21, 27, 31, 33, 8, 342000000, 1940000000),
(1, '2025059', '2025-05-11', 3, 8, 13, 19, 25, 29, 10, 349000000, 1920000000),
(1, '2025058', '2025-05-08', 6, 12, 18, 24, 28, 32, 2, 353000000, 1900000000),
(1, '2025057', '2025-05-04', 11, 16, 22, 26, 30, 33, 13, 344000000, 1880000000),
(1, '2025056', '2025-05-01', 4, 9, 15, 20, 23, 31, 1, 358000000, 1860000000),
(1, '2025055', '2025-04-27', 5, 10, 17, 21, 27, 32, 16, 346000000, 1840000000),
(1, '2025054', '2025-04-24', 7, 13, 19, 25, 28, 30, 9, 341000000, 1820000000),
(1, '2025053', '2025-04-20', 2, 6, 12, 18, 24, 29, 5, 357000000, 1800000000),
(1, '2025052', '2025-04-17', 8, 14, 20, 23, 27, 33, 11, 343000000, 1780000000),
(1, '2025051', '2025-04-13', 1, 11, 16, 22, 26, 31, 7, 350000000, 1760000000),
(1, '2025050', '2025-04-10', 9, 15, 18, 24, 29, 32, 3, 348000000, 1740000000),
(1, '2025049', '2025-04-06', 3, 7, 14, 19, 25, 30, 12, 354000000, 1720000000),
(1, '2025048', '2025-04-03', 5, 12, 17, 21, 28, 33, 6, 345000000, 1700000000),
(1, '2025047', '2025-03-30', 10, 16, 22, 26, 29, 31, 15, 339000000, 1680000000),
(1, '2025046', '2025-03-27', 2, 8, 13, 20, 23, 27, 4, 352000000, 1660000000),
(1, '2025045', '2025-03-23', 6, 11, 19, 24, 30, 32, 9, 347000000, 1640000000),
(1, '2025044', '2025-03-20', 4, 9, 15, 18, 22, 28, 14, 351000000, 1620000000),
(1, '2025043', '2025-03-16', 7, 14, 20, 23, 27, 33, 1, 346000000, 1600000000),
(1, '2025042', '2025-03-13', 1, 10, 16, 21, 25, 29, 8, 359000000, 1580000000),
(1, '2025041', '2025-03-09', 11, 15, 18, 24, 26, 30, 10, 344000000, 1560000000);

-- 样本大乐透历史开奖数据 (最近30期示例)
INSERT INTO lottery_data (lottery_type, period, draw_date, red_1, red_2, red_3, red_4, red_5, red_6, blue_1, blue_2, sales_amount, pool_amount) VALUES
(2, '25069', '2025-06-18', 3, 8, 14, 22, 29, NULL, 5, 11, 295000000, 820000000),
(2, '25068', '2025-06-15', 5, 12, 19, 25, 33, NULL, 2, 9, 288000000, 810000000),
(2, '25067', '2025-06-12', 7, 11, 18, 24, 31, NULL, 4, 10, 302000000, 800000000),
(2, '25066', '2025-06-08', 2, 9, 15, 23, 28, NULL, 7, 12, 285000000, 790000000),
(2, '25065', '2025-06-05', 4, 10, 17, 21, 30, NULL, 1, 8, 296000000, 780000000),
(2, '25064', '2025-06-01', 6, 13, 20, 26, 35, NULL, 3, 6, 291000000, 770000000),
(2, '25063', '2025-05-29', 1, 8, 16, 22, 27, NULL, 9, 11, 287000000, 760000000),
(2, '25062', '2025-05-25', 9, 14, 21, 28, 34, NULL, 5, 10, 299000000, 750000000),
(2, '25061', '2025-05-22', 3, 7, 12, 19, 25, NULL, 2, 8, 294000000, 740000000),
(2, '25060', '2025-05-18', 10, 15, 23, 29, 32, NULL, 6, 12, 286000000, 730000000),
(2, '25059', '2025-05-15', 2, 11, 18, 24, 30, NULL, 4, 7, 293000000, 720000000),
(2, '25058', '2025-05-11', 5, 6, 14, 20, 33, NULL, 1, 9, 298000000, 710000000),
(2, '25057', '2025-05-08', 8, 13, 17, 25, 31, NULL, 8, 10, 284000000, 700000000),
(2, '25056', '2025-05-04', 1, 9, 19, 22, 28, NULL, 3, 11, 297000000, 690000000),
(2, '25055', '2025-05-01', 4, 12, 16, 26, 35, NULL, 5, 7, 289000000, 680000000),
(2, '25054', '2025-04-27', 7, 10, 15, 21, 29, NULL, 2, 6, 292000000, 670000000),
(2, '25053', '2025-04-24', 3, 8, 20, 24, 32, NULL, 9, 12, 286000000, 660000000),
(2, '25052', '2025-04-20', 6, 14, 18, 23, 27, NULL, 4, 10, 301000000, 650000000),
(2, '25051', '2025-04-17', 11, 17, 22, 28, 34, NULL, 1, 5, 283000000, 640000000),
(2, '25050', '2025-04-13', 2, 5, 13, 19, 30, NULL, 7, 11, 295000000, 630000000),
(2, '25049', '2025-04-10', 9, 15, 21, 26, 33, NULL, 3, 8, 290000000, 620000000),
(2, '25048', '2025-04-06', 4, 8, 14, 20, 31, NULL, 6, 9, 287000000, 610000000),
(2, '25047', '2025-04-03', 1, 10, 16, 24, 29, NULL, 2, 12, 293000000, 600000000),
(2, '25046', '2025-03-30', 7, 12, 19, 25, 35, NULL, 5, 10, 288000000, 590000000),
(2, '25045', '2025-03-27', 3, 11, 18, 23, 27, NULL, 4, 7, 296000000, 580000000),
(2, '25044', '2025-03-23', 6, 9, 15, 22, 30, NULL, 8, 11, 282000000, 570000000),
(2, '25043', '2025-03-20', 2, 14, 20, 26, 33, NULL, 1, 6, 291000000, 560000000),
(2, '25042', '2025-03-16', 5, 8, 17, 24, 28, NULL, 3, 9, 294000000, 550000000),
(2, '25041', '2025-03-13', 10, 13, 21, 29, 34, NULL, 6, 12, 285000000, 540000000),
(2, '25040', '2025-03-09', 1, 7, 16, 22, 31, NULL, 2, 10, 289000000, 530000000);
