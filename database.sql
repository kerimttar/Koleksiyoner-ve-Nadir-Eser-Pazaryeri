-- ============================================================================
-- RetroLab - Antika ve Koleksiyon Pazaryeri Otomasyon Sistemi
-- Veritabanı Şeması, Otomasyon Tetikleyicileri ve Başlangıç Verileri (PostgreSQL)
-- ============================================================================

-- 1. KULLANICILAR TABLOSU (Tekil Hesap + 4 Granüler Admin Alt Rolü)
CREATE TABLE IF NOT EXISTS users (
    user_id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'User', -- 'User', 'SuperAdmin', 'AuctionAdmin', 'AccountingAdmin', 'ModerationAdmin', 'CuratorAdmin', 'Banned'
    seller_status VARCHAR(20) NOT NULL DEFAULT 'None', -- 'None', 'Pending', 'Approved', 'Rejected'
    iban VARCHAR(34),
    store_name VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 2. ÜRÜNLER, NADİR ESERLER, MÜZAYEDE VE ÖDEME KİLİDİ TABLOSU
CREATE TABLE IF NOT EXISTS products (
    product_id SERIAL PRIMARY KEY,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    title VARCHAR(150) NOT NULL,
    description TEXT,
    category VARCHAR(50) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    stock INT NOT NULL DEFAULT 1,
    image_path VARCHAR(255),
    is_rare_request BOOLEAN NOT NULL DEFAULT FALSE,
    rare_approved BOOLEAN NOT NULL DEFAULT FALSE,
    origin_country VARCHAR(100),
    estimated_value DECIMAL(10, 2),
    certificate_code VARCHAR(50),
    sale_type VARCHAR(20) NOT NULL DEFAULT 'direct', -- 'direct' (Sabit Fiyat) | 'auction' (Müzayede)
    current_bid DECIMAL(10, 2) NOT NULL DEFAULT 0,
    highest_bidder_id INT NULL REFERENCES users(user_id),
    highest_max_bid DECIMAL(10, 2) NOT NULL DEFAULT 0,
    reserve_price DECIMAL(10, 2) NULL,
    auction_end_time TIMESTAMP NULL,
    initial_end_time TIMESTAMP NULL,
    locked_by INT NULL REFERENCES users(user_id),
    lock_expires_at TIMESTAMP NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 3. SİPARİŞLER TABLOSU (Escrow, Kargo Takip ve Otomatik Serbest Bırakma)
CREATE TABLE IF NOT EXISTS orders (
    order_id SERIAL PRIMARY KEY,
    buyer_id INT NOT NULL REFERENCES users(user_id),
    total_amount NUMERIC(10, 2) NOT NULL DEFAULT 0,
    status VARCHAR(30) NOT NULL DEFAULT 'Escrow (Güvende)', -- 'Escrow (Güvende)', 'Kargoda', 'Tamamlandı'
    shipping_address TEXT,
    tracking_number VARCHAR(100) NULL,
    ship_deadline TIMESTAMP NULL,
    shipped_at TIMESTAMP NULL,
    escrow_release_at TIMESTAMP NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 4. SİPARİŞ KALEMLERİ TABLOSU
CREATE TABLE IF NOT EXISTS order_items (
    order_item_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(product_id),
    quantity INT NOT NULL,
    unit_price NUMERIC(10, 2) NOT NULL
);

-- 5. PAZARLIK TEKLİFLERİ TABLOSU (Sabit Fiyatlı Ürünler)
CREATE TABLE IF NOT EXISTS offers (
    offer_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    buyer_id INT NOT NULL REFERENCES users(user_id),
    offered_price DECIMAL(10, 2) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'pending', -- 'pending', 'accepted', 'rejected', 'used'
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 6. CANLI MÜZAYEDE PEY GEÇMİŞİ VE OTOMATİK TEKLİF TABLOSU
CREATE TABLE IF NOT EXISTS bids (
    bid_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    bidder_id INT NOT NULL REFERENCES users(user_id),
    bid_amount DECIMAL(10, 2) NOT NULL,
    max_auto_bid DECIMAL(10, 2) NULL,
    is_auto_bid BOOLEAN NOT NULL DEFAULT FALSE,
    bid_time TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 7. MÜZAYEDE %10 KATILIM TEMİNATI BLOKE TABLOSU
CREATE TABLE IF NOT EXISTS auction_deposits (
    deposit_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    deposit_amount DECIMAL(10, 2) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Blocked', -- 'Blocked', 'Released', 'Applied'
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(product_id, user_id)
);

-- 8. YÖNETİCİ DENETİM KAYITLARI (AUDIT LOGS)
CREATE TABLE IF NOT EXISTS audit_logs (
    log_id SERIAL PRIMARY KEY,
    admin_id INT REFERENCES users(user_id),
    admin_name VARCHAR(100),
    admin_role VARCHAR(50),
    action_type VARCHAR(100),
    target_info VARCHAR(255),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================================
-- OTOMASYON TETİKLEYİCİSİ: Müzayede İlk Bitiş Zamanı (Maks. 2 Saat Uzatma Sınırı İçin)
-- ============================================================================
CREATE OR REPLACE FUNCTION set_initial_auction_end_time()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.sale_type = 'auction' AND NEW.initial_end_time IS NULL THEN
        NEW.initial_end_time := NEW.auction_end_time;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_set_initial_end_time ON products;
CREATE TRIGGER trg_set_initial_end_time
BEFORE INSERT ON products
FOR EACH ROW
EXECUTE FUNCTION set_initial_auction_end_time();

-- ============================================================================
-- ÖRNEK BAŞLANGIÇ VERİLERİ (SEED DATA)
-- Not: Varsayılan test hesaplarının şifresi '1234' olup ilk girişte SHA-256'ya yükseltilir.
-- ============================================================================
INSERT INTO users (full_name, email, password_hash, role, seller_status, store_name, iban) VALUES
('Genel Yönetici', 'admin@retrolab.com', '1234', 'SuperAdmin', 'Approved', 'RetroLab Merkez', 'TR000000000000000000000001'),
('Murat Müzayede', 'muzayede@retrolab.com', '1234', 'AuctionAdmin', 'None', NULL, NULL),
('Selin Muhasebe', 'muhasebe@retrolab.com', '1234', 'AccountingAdmin', 'None', NULL, NULL),
('Can Moderasyon', 'moderasyon@retrolab.com', '1234', 'ModerationAdmin', 'None', NULL, NULL),
('Zeynep Eksper', 'eksper@retrolab.com', '1234', 'CuratorAdmin', 'None', NULL, NULL),
('Ahmet Antikacı', 'satici@retrolab.com', '1234', 'User', 'Approved', 'Kadıköy Antika Evi', 'TR120006200000001234567890'),
('Kerim Koleksiyoner', 'alici@retrolab.com', '1234', 'User', 'None', NULL, NULL)
ON CONFLICT (email) DO NOTHING;

INSERT INTO products (seller_id, title, description, category, price, stock, is_rare_request, rare_approved, origin_country, estimated_value, certificate_code, sale_type) VALUES
(6, '1920 Model Kurmalı Cep Saati', 'Gümüş kasa, çalışır durumda koleksiyonluk cep saati.', 'Saat & Aksesuar', 14500.00, 1, TRUE, TRUE, 'İsviçre', 18000.00, 'RL-CERT-1920-884', 'direct'),
(6, 'Bakır İşlemeli Osmanlı Kahve Cezvesi', 'El dövmesi, dönem işi antika cezve.', 'Ev & Dekorasyon', 3200.00, 1, TRUE, FALSE, 'Anadolu', 4500.00, NULL, 'direct'),
(6, '1985 Retro Walkman Kasetçalar', 'Temiz kondisyonda nostaljik müzik çalar.', 'Elektronik', 1850.00, 3, FALSE, FALSE, 'Japonya', NULL, NULL, 'direct');
