-- ============================================================================
-- RetroLab PostgreSQL Schema & Seed Data
-- ============================================================================

-- 1. KULLANICILAR (Tekil Hesap + Granüler Admin Rolleri + Yaptırım/IBAN Alanları)
CREATE TABLE IF NOT EXISTS users (
    user_id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(30) NOT NULL DEFAULT 'User', -- 'User', 'SuperAdmin', 'CuratorAdmin', 'AuctionAdmin', 'AccountingAdmin', 'ModerationAdmin', 'Banned'
    seller_status VARCHAR(20) NOT NULL DEFAULT 'None', -- 'None', 'Pending', 'Approved', 'Rejected', 'Revoked'
    store_name VARCHAR(100),
    iban VARCHAR(34),
    iban_status VARCHAR(20) DEFAULT 'PENDING', -- 'PENDING', 'APPROVED'
    warning_count INT NOT NULL DEFAULT 0,
    violation_count INT NOT NULL DEFAULT 0,
    bid_restricted BOOLEAN NOT NULL DEFAULT FALSE,
    buy_restricted BOOLEAN NOT NULL DEFAULT FALSE,
    restriction_reason TEXT,
    buyer_flagged BOOLEAN NOT NULL DEFAULT FALSE,
    seller_flagged BOOLEAN NOT NULL DEFAULT FALSE,
    flag_reason TEXT,
    seller_revoked_at TIMESTAMP NULL,
    seller_reapply_override BOOLEAN NOT NULL DEFAULT FALSE,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. ÜRÜNLER, NADİR ESERLER & MÜZAYEDE ALANLARI
CREATE TABLE IF NOT EXISTS products (
    product_id SERIAL PRIMARY KEY,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    title VARCHAR(200) NOT NULL,
    description TEXT,
    category VARCHAR(50) NOT NULL,
    price DECIMAL(12, 2) NOT NULL,
    stock INT NOT NULL DEFAULT 1,
    image_path VARCHAR(255),

    -- Nadir eser & ekspertiz
    is_rare_request BOOLEAN NOT NULL DEFAULT FALSE,
    rare_approved BOOLEAN NOT NULL DEFAULT FALSE,
    origin_country VARCHAR(150),
    estimated_value DECIMAL(12, 2),
    certificate_code VARCHAR(50),

    -- Düzenleme onay akışı & moderasyon
    approval_status VARCHAR(30) NOT NULL DEFAULT 'APPROVED', -- 'APPROVED', 'PENDING_REVIEW'
    approved_snapshot_title VARCHAR(200),
    approved_snapshot_desc TEXT,
    approved_snapshot_origin VARCHAR(150),
    approved_snapshot_image TEXT,
    pending_desc TEXT,
    pending_origin VARCHAR(150),
    pending_image TEXT,
    is_hidden_by_moderation BOOLEAN NOT NULL DEFAULT FALSE,

    -- Ödeme kilidi
    locked_by INT NULL REFERENCES users(user_id),
    lock_expires_at TIMESTAMP NULL,

    -- Satış türü & müzayede
    sale_type VARCHAR(20) NOT NULL DEFAULT 'direct', -- 'direct', 'auction'
    reserve_price DECIMAL(12, 2) NULL,
    current_bid DECIMAL(12, 2) NOT NULL DEFAULT 0,
    highest_bidder_id INT NULL REFERENCES users(user_id),
    highest_max_bid DECIMAL(12, 2) NOT NULL DEFAULT 0,
    second_bidder_id INT NULL REFERENCES users(user_id),
    second_bid_amount DECIMAL(12, 2) NULL,
    second_highest_bid DECIMAL(12, 2) NULL,
    auction_stage VARCHAR(40) DEFAULT 'ACTIVE', -- 'ACTIVE', 'RESERVE_DECISION', 'WINNER_PAYMENT', 'SECOND_BIDDER', 'UNSOLD', 'COMPLETED', 'CANCELLED', 'pending_admin_review'
    auction_start_time TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    auction_end_time TIMESTAMP NULL,
    initial_end_time TIMESTAMP NULL,
    stage_deadline TIMESTAMP NULL,
    reserve_decision_deadline TIMESTAMP NULL,
    winner_payment_deadline TIMESTAMP NULL,

    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Yeni müzayede eklendiğinde initial_end_time otomatik olarak auction_end_time ile eşitlenir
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

-- 3. SİPARİŞLER & SİPARİŞ KALEMLERİ
CREATE TABLE IF NOT EXISTS orders (
    order_id SERIAL PRIMARY KEY,
    buyer_id INT NOT NULL REFERENCES users(user_id),
    product_id INT NULL REFERENCES products(product_id),
    quantity INT DEFAULT 1,
    total_price DECIMAL(12, 2) NULL,
    total_amount DECIMAL(12, 2) NOT NULL DEFAULT 0,
    shipping_address TEXT,
    status VARCHAR(80) NOT NULL DEFAULT 'Tamamlandı',
    delay_penalized BOOLEAN NOT NULL DEFAULT FALSE,
    shipping_timer_paused BOOLEAN NOT NULL DEFAULT FALSE,
    shipping_paused_at TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    order_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    completed_at TIMESTAMP NULL
);

CREATE TABLE IF NOT EXISTS order_items (
    order_item_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(product_id),
    quantity INT NOT NULL,
    unit_price DECIMAL(12, 2) NOT NULL
);

-- 4. PAZARLIK / TEKLİF ZİNCİRİ
CREATE TABLE IF NOT EXISTS offers (
    offer_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    buyer_id INT NOT NULL REFERENCES users(user_id),
    offered_price DECIMAL(12, 2) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'pending', -- 'pending', 'accepted', 'rejected', 'expired'
    round_count INT NOT NULL DEFAULT 1,
    last_offered_by INT NULL REFERENCES users(user_id),
    remaining_seconds BIGINT NULL,
    expires_at TIMESTAMP NULL,
    reserved_until TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 5. MÜZAYEDE PEY GEÇMİŞİ, TEMİNAT & MEN LİSTESİ
CREATE TABLE IF NOT EXISTS bids (
    bid_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    bidder_id INT NOT NULL REFERENCES users(user_id),
    bid_amount DECIMAL(12, 2) NOT NULL,
    max_auto_bid DECIMAL(12, 2) NULL,
    is_auto_bid BOOLEAN NOT NULL DEFAULT FALSE,
    is_cancelled BOOLEAN NOT NULL DEFAULT FALSE,
    is_suspicious BOOLEAN NOT NULL DEFAULT FALSE,
    suspicious_reason TEXT,
    cancelled_by INT NULL REFERENCES users(user_id),
    cancelled_at TIMESTAMP NULL,
    bid_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS auction_deposits (
    deposit_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    deposit_amount DECIMAL(12, 2) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Blocked', -- 'Blocked', 'Released', 'Refunded', 'Forfeited', 'Applied'
    decision_status VARCHAR(40) NOT NULL DEFAULT 'NONE',
    decided_by_admin_id INT NULL REFERENCES users(user_id),
    decided_at TIMESTAMP NULL,
    executed_by_admin_id INT NULL REFERENCES users(user_id),
    executed_at TIMESTAMP NULL,
    refunded_at TIMESTAMP NULL,
    decision_note TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (product_id, user_id)
);

CREATE TABLE IF NOT EXISTS auction_bans (
    ban_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    banned_by INT NULL REFERENCES users(user_id),
    reason TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (product_id, user_id)
);

-- 6. KİLİT BEKLEME SÜRELERİ & İHLAL KAYITLARI
CREATE TABLE IF NOT EXISTS product_lock_cooldowns (
    cooldown_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    cooldown_until TIMESTAMP NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_lock_cooldown_user_prod
ON product_lock_cooldowns(user_id, product_id, cooldown_until DESC);

CREATE TABLE IF NOT EXISTS violation_logs (
    violation_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    role_context VARCHAR(20) NOT NULL, -- 'BUYER', 'SELLER'
    violation_type VARCHAR(50) NOT NULL, -- 'UNPAID_OFFER', 'UNPAID_AUCTION', 'CARGO_DELAY'
    related_id INT NULL,
    description TEXT NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS idx_violation_user_date
ON violation_logs(user_id, role_context, created_at DESC);

CREATE TABLE IF NOT EXISTS user_violations (
    violation_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    violation_type VARCHAR(50) NOT NULL,
    reference_id INT NULL,
    description TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 7. MESAJLAR, BİLDİRİMLER & ŞİKAYETLER
CREATE TABLE IF NOT EXISTS messages (
    message_id SERIAL PRIMARY KEY,
    product_id INT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    order_id INT NULL REFERENCES orders(order_id) ON DELETE CASCADE,
    sender_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    receiver_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    content TEXT NOT NULL,
    is_read BOOLEAN NOT NULL DEFAULT FALSE,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_by INT NULL REFERENCES users(user_id),
    deleted_at TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS notifications (
    notification_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    category VARCHAR(30) NOT NULL DEFAULT 'Sistem',
    title VARCHAR(150) NOT NULL,
    message TEXT NOT NULL,
    related_screen VARCHAR(50) NULL,
    related_id INT NULL,
    is_read BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS idx_notifications_user_unread
ON notifications(user_id, is_read, created_at DESC);

CREATE TABLE IF NOT EXISTS reports (
    report_id SERIAL PRIMARY KEY,
    reporter_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    target_type VARCHAR(30) NOT NULL, -- 'PRODUCT', 'REVIEW', 'MESSAGE', 'USER'
    target_id INT NOT NULL,
    target_summary VARCHAR(250),
    reason_category VARCHAR(80) NOT NULL,
    description TEXT NOT NULL,
    evidence_note TEXT,
    status VARCHAR(30) NOT NULL DEFAULT 'OPEN', -- 'OPEN', 'REVIEWED', 'DISMISSED'
    reviewed_by INT NULL REFERENCES users(user_id),
    admin_note TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    resolved_at TIMESTAMP NULL
);

-- 8. ANLAŞMAZLIKLAR (DISPUTES - DÖRT GÖZ KONTROLLÜ) & SATICI HAK EDİŞLERİ
CREATE TABLE IF NOT EXISTS disputes (
    dispute_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id) ON DELETE CASCADE,
    buyer_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    reason TEXT NOT NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'WAITING_SELLER', -- 'WAITING_SELLER', 'OPEN', 'ESCALATED_ADMIN', 'AWAITING_SECOND_APPROVAL', 'RESOLVED'
    dispute_type VARCHAR(30) NOT NULL DEFAULT 'PRE_RELEASE', -- 'PRE_RELEASE', 'POST_ESCROW_14D'
    seller_response TEXT,
    seller_responded_at TIMESTAMP NULL,
    seller_response_deadline TIMESTAMP DEFAULT (CURRENT_TIMESTAMP + INTERVAL '3 days'),
    return_tracking_number VARCHAR(100),
    return_shipped_at TIMESTAMP NULL,
    return_delivery_deadline TIMESTAMP NULL,
    buyer_refund_percent INT NOT NULL DEFAULT 0,
    buyer_refund_amount DECIMAL(12, 2) NULL,
    seller_payout_amount DECIMAL(12, 2) NULL,
    clawback_amount DECIMAL(12, 2) NOT NULL DEFAULT 0,
    decided_by_admin_id INT NULL REFERENCES users(user_id),
    executed_by_admin_id INT NULL REFERENCES users(user_id),
    first_admin_id INT NULL,
    first_decision VARCHAR(40),
    second_admin_id INT NULL,
    final_decision VARCHAR(40),
    auction_admin_opinion TEXT,
    auction_admin_id INT NULL REFERENCES users(user_id),
    auction_admin_reviewed_at TIMESTAMP NULL,
    admin_note TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    resolved_at TIMESTAMP NULL
);

CREATE TABLE IF NOT EXISTS seller_payouts (
    payout_id SERIAL PRIMARY KEY,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    requested_amount DECIMAL(12, 2) NOT NULL,
    iban_snapshot VARCHAR(50),
    status VARCHAR(30) NOT NULL DEFAULT 'PENDING', -- 'PENDING', 'FROZEN_SUSPENDED', 'PAID'
    note TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    processed_at TIMESTAMP NULL
);

-- 9. SİSTEM PARAMETRELERİ & DENETİM KAYITLARI (AUDIT LOGS)
CREATE TABLE IF NOT EXISTS system_parameters (
    param_key VARCHAR(64) PRIMARY KEY,
    param_value VARCHAR(64) NOT NULL,
    data_type VARCHAR(20) NOT NULL DEFAULT 'INT', -- 'INT', 'DECIMAL', 'TEXT'
    category VARCHAR(30) NOT NULL, -- 'SURELER', 'FINANS', 'TEKLIF_MUZAYEDE'
    owner_role VARCHAR(30) NOT NULL, -- 'ANA_ADMIN', 'MUHASEBE', 'MUZAYEDE'
    description TEXT NOT NULL,
    updated_by INT NULL,
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS audit_logs (
    log_id SERIAL PRIMARY KEY,
    admin_id INT NULL REFERENCES users(user_id),
    admin_name VARCHAR(100),
    admin_role VARCHAR(50),
    admin_sub_role VARCHAR(30),
    action_type VARCHAR(100),
    target_info VARCHAR(255),
    details TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================================
-- VARSAYILAN SİSTEM PARAMETRELERİ
-- ============================================================================
INSERT INTO system_parameters (param_key, param_value, data_type, category, owner_role, description) VALUES
-- SÜRELER
('PAYMENT_LOCK_MINUTES', '15', 'INT', 'SURELER', 'ANA_ADMIN', 'Ödeme ekranı ürün kilitleme süresi (dakika)'),
('LOCK_COOLDOWN_MINUTES', '30', 'INT', 'SURELER', 'ANA_ADMIN', 'Kilidi dolan alıcının aynı tekil ürünü tekrar kilitleme bekleme süresi (dakika)'),
('SELLER_SHIPPING_DAYS', '3', 'INT', 'SURELER', 'ANA_ADMIN', 'Satıcının ürünü kargoya verme süresi (iş günü)'),
('ESTIMATED_DELIVERY_DAYS', '5', 'INT', 'SURELER', 'ANA_ADMIN', 'Kargo takip verisi yoksa tahmini teslim süresi (iş günü)'),
('ESCROW_AUTO_RELEASE_DAYS', '7', 'INT', 'SURELER', 'ANA_ADMIN', 'Teslim sonrası otomatik bakiye serbest bırakma süresi (gün)'),
('POST_RELEASE_RETURN_DAYS', '14', 'INT', 'SURELER', 'ANA_ADMIN', 'Teslimden sonra iade talep penceresi (gün)'),
('SELLER_DISPUTE_REPLY_DAYS', '3', 'INT', 'SURELER', 'ANA_ADMIN', 'İade/anlaşmazlık talebine satıcı yanıt süresi (gün)'),
('ADMIN_DISPUTE_TARGET_DAYS', '5', 'INT', 'SURELER', 'ANA_ADMIN', 'Admin anlaşmazlık/askı kararı hedef süresi (iş günü)'),
('CARGO_DELAY_THRESHOLD_COUNT', '3', 'INT', 'SURELER', 'ANA_ADMIN', 'Satıcı kargo gecikme uyarı eşiği (adet)'),
('CARGO_DELAY_WINDOW_DAYS', '30', 'INT', 'SURELER', 'ANA_ADMIN', 'Satıcı kargo gecikme değerlendirme penceresi (gün)'),
('UNPAID_OFFER_THRESHOLD_COUNT', '3', 'INT', 'SURELER', 'ANA_ADMIN', 'Alıcı ödenmeyen teklif/müzayede uyarı eşiği (adet)'),
('UNPAID_OFFER_WINDOW_DAYS', '90', 'INT', 'SURELER', 'ANA_ADMIN', 'Alıcı ödenmeyen teklif değerlendirme penceresi (gün)'),
('REVOKED_REAPPLY_DAYS', '90', 'INT', 'SURELER', 'ANA_ADMIN', 'Yetkisi kalıcı geri alınan satıcının yeniden başvuru bekleme süresi (gün)'),

-- FİNANS
('PLATFORM_COMMISSION_RATE', '8.00', 'DECIMAL', 'FINANS', 'MUHASEBE', 'Standart ürün platform komisyon oranı (%)'),
('AUCTION_COMMISSION_RATE', '10.00', 'DECIMAL', 'FINANS', 'MUHASEBE', 'Müzayede satışı komisyon oranı (%)'),
('COMMISSION_RATE_STANDARD', '8', 'INT', 'FINANS', 'MUHASEBE', 'Standart sabit fiyatlı ürünler için platform komisyon oranı (%)'),
('COMMISSION_RATE_AUCTION', '12', 'INT', 'FINANS', 'MUHASEBE', 'Müzayede ürünleri için platform komisyon oranı (%)'),
('IBAN_PAYOUT_PERIOD_DAYS', '7', 'INT', 'FINANS', 'MUHASEBE', 'Satıcı IBAN ödeme periyodu (gün - Haftalık=7)'),
('MIN_PAYOUT_AMOUNT', '500.00', 'DECIMAL', 'FINANS', 'MUHASEBE', 'IBAN aktarımı için asgari ödeme tutarı (TL)'),

-- TEKLİF VE MÜZAYEDE
('OFFER_VALIDITY_HOURS', '48', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Pazarlıklı teklif geçerlilik süresi (saat)'),
('COUNTER_OFFER_VALIDITY_HOURS', '48', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Karşı teklif geçerlilik süresi (saat)'),
('MAX_NEGOTIATION_ROUNDS', '3', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Bir teklif zincirindeki azami pazarlık tur sayısı'),
('OFFER_RESERVATION_HOURS', '24', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Teklif kabulünden sonra alıcıya rezervasyon süresi (saat)'),
('AUCTION_DURATION_OPTIONS', '3,5,7', 'TEXT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Müzayede süre seçenekleri (gün)'),
('AUCTION_DEPOSIT_RATE', '10.00', 'DECIMAL', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Müzayede katılım teminatı oranı (%)'),
('AUCTION_EXTEND_TRIGGER_MINS', '5', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Müzayede bitişine kala süre uzatmayı tetikleyen son dakika'),
('AUCTION_EXTEND_ADD_MINS', '5', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Son dakikalarda teklif gelince eklenecek süre (dakika)'),
('AUCTION_MAX_EXTEND_MINS', '120', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Müzayede toplam süre uzatma üst sınırı (dakika - 2 saat)'),
('AUCTION_RESERVE_DECISION_HOURS', '48', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Rezerv karşılanmadığında satıcı karar süresi (saat)'),
('AUCTION_WINNER_PAY_HOURS', '48', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Müzayede kazananı ödeme süresi (saat)'),
('AUCTION_SECOND_BIDDER_HOURS', '24', 'INT', 'TEKLIF_MUZAYEDE', 'MUZAYEDE', 'Ödemeyen kazananda 2. en yüksek teklif sahibine tanınan süre (saat)')
ON CONFLICT (param_key) DO NOTHING;

-- ============================================================================
-- ÖRNEK BAŞLANGIÇ VERİLERİ (SEED DATA)
-- ============================================================================
INSERT INTO users (full_name, email, password_hash, role, seller_status, store_name, iban) VALUES
('Genel Yönetici', 'admin@retrolab.com', '1234', 'SuperAdmin', 'Approved', 'RetroLab Merkez', 'TR000000000000000000000001'),
('Zeynep Eksper', 'eksper@retrolab.com', '1234', 'CuratorAdmin', 'None', NULL, NULL),
('Murat Müzayede', 'muzayede@retrolab.com', '1234', 'AuctionAdmin', 'None', NULL, NULL),
('Selin Muhasebe', 'muhasebe@retrolab.com', '1234', 'AccountingAdmin', 'None', NULL, NULL),
('Can Moderasyon', 'moderasyon@retrolab.com', '1234', 'ModerationAdmin', 'None', NULL, NULL),
('Ahmet Antikacı', 'satici@retrolab.com', '1234', 'User', 'Approved', 'Kadıköy Antika Evi', 'TR120006200000001234567890'),
('Kerim Koleksiyoner', 'alici@retrolab.com', '1234', 'User', 'None', NULL, NULL)
ON CONFLICT (email) DO NOTHING;

INSERT INTO products (seller_id, title, description, category, price, stock, is_rare_request, rare_approved, origin_country, estimated_value, certificate_code)
SELECT u.user_id, v.title, v.description, v.category, v.price, v.stock, v.is_rare_request, v.rare_approved, v.origin_country, v.estimated_value, v.certificate_code
FROM (
    VALUES
        ('1920 Model Kurmalı Cep Saati', 'Gümüş kasa, çalışır durumda koleksiyonluk cep saati.', 'Saat & Aksesuar', 14500.00, 1, TRUE, TRUE, 'İsviçre', 18000.00, 'RL-CERT-1920-884'),
        ('Bakır İşlemeli Osmanlı Kahve Cezvesi', 'El dövmesi, dönem işi antika cezve.', 'Ev & Dekorasyon', 3200.00, 1, TRUE, FALSE, 'Anadolu', 4500.00, NULL),
        ('1985 Retro Walkman Kasetçalar', 'Temiz kondisyonda nostaljik müzik çalar.', 'Elektronik', 1850.00, 3, FALSE, FALSE, 'Japonya', NULL, NULL)
) AS v(title, description, category, price, stock, is_rare_request, rare_approved, origin_country, estimated_value, certificate_code)
CROSS JOIN (SELECT user_id FROM users WHERE email = 'satici@retrolab.com' LIMIT 1) AS u
WHERE NOT EXISTS (SELECT 1 FROM products p WHERE p.title = v.title);
