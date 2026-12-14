-- ============================================================================
-- RETROLAB POSTGRESQL VERİTABANI ŞEMASI (GÜNCEL, TEK PARÇA & HATASIZ)
-- Sıfırdan kurulumda veya mevcut veritabanında tekrar çalıştırılabilir.
-- ============================================================================

-- 1. KULLANICILAR (USERS)
CREATE TABLE IF NOT EXISTS users (
    user_id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(30) NOT NULL DEFAULT 'User', -- 'User', 'SuperAdmin', 'CuratorAdmin', 'AuctionAdmin', 'AccountingAdmin', 'ModerationAdmin'
    admin_sub_role VARCHAR(30) NULL,
    seller_status VARCHAR(20) NOT NULL DEFAULT 'None', -- 'None', 'Pending', 'Approved', 'Rejected', 'Suspended', 'Revoked'
    store_name VARCHAR(150) NULL,
    iban VARCHAR(34) NULL,
    iban_status VARCHAR(20) NOT NULL DEFAULT 'NONE', -- 'NONE', 'PENDING', 'APPROVED', 'VERIFIED', 'REJECTED'
    is_suspended BOOLEAN NOT NULL DEFAULT FALSE,
    is_banned BOOLEAN NOT NULL DEFAULT FALSE,
    ban_reason TEXT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    seller_revoked_at TIMESTAMP NULL,
    seller_reapply_override BOOLEAN NOT NULL DEFAULT FALSE,
    buyer_flagged BOOLEAN NOT NULL DEFAULT FALSE,
    seller_flagged BOOLEAN NOT NULL DEFAULT FALSE,
    flag_reason TEXT NULL,
    violation_count INT NOT NULL DEFAULT 0,
    warning_count INT NOT NULL DEFAULT 0,
    bid_restricted BOOLEAN NOT NULL DEFAULT FALSE,
    buy_restricted BOOLEAN NOT NULL DEFAULT FALSE,
    restriction_reason TEXT NULL,
    seller_rating DECIMAL(3, 2) NOT NULL DEFAULT 0.00,
    rating_count INT NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE users
    ADD COLUMN IF NOT EXISTS admin_sub_role VARCHAR(30) NULL,
    ADD COLUMN IF NOT EXISTS seller_status VARCHAR(20) NOT NULL DEFAULT 'None',
    ADD COLUMN IF NOT EXISTS store_name VARCHAR(150) NULL,
    ADD COLUMN IF NOT EXISTS iban VARCHAR(34) NULL,
    ADD COLUMN IF NOT EXISTS iban_status VARCHAR(20) NOT NULL DEFAULT 'NONE',
    ADD COLUMN IF NOT EXISTS is_suspended BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS is_banned BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS ban_reason TEXT NULL,
    ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS seller_revoked_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS seller_reapply_override BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS buyer_flagged BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS seller_flagged BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS flag_reason TEXT NULL,
    ADD COLUMN IF NOT EXISTS violation_count INT NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS warning_count INT NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS bid_restricted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS buy_restricted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS restriction_reason TEXT NULL,
    ADD COLUMN IF NOT EXISTS seller_rating DECIMAL(3, 2) NOT NULL DEFAULT 0.00,
    ADD COLUMN IF NOT EXISTS rating_count INT NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;

-- 2. ÜRÜNLER VE NADİR ESERLER (PRODUCTS)
CREATE TABLE IF NOT EXISTS products (
    product_id SERIAL PRIMARY KEY,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    title VARCHAR(150) NOT NULL,
    description TEXT NULL,
    category VARCHAR(50) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    stock INT NOT NULL DEFAULT 1,
    image_path VARCHAR(255) NULL,
    shipping_info VARCHAR(150) NOT NULL DEFAULT 'Ücretsiz Kargo',
    is_approved BOOLEAN NOT NULL DEFAULT TRUE,
    is_hidden_by_moderation BOOLEAN NOT NULL DEFAULT FALSE,
    is_rare_request BOOLEAN NOT NULL DEFAULT FALSE,
    rare_approved BOOLEAN NOT NULL DEFAULT FALSE,
    origin_country VARCHAR(100) NULL,
    origin VARCHAR(100) NULL,
    estimated_value DECIMAL(10, 2) NULL,
    certificate_code VARCHAR(50) NULL,
    cert_revoked BOOLEAN NOT NULL DEFAULT FALSE,
    cert_revoke_reason TEXT NULL,
    sale_type VARCHAR(20) NOT NULL DEFAULT 'direct', -- 'direct' | 'auction'
    current_bid DECIMAL(10, 2) NOT NULL DEFAULT 0,
    highest_bidder_id INT NULL REFERENCES users(user_id),
    highest_max_bid DECIMAL(10, 2) NOT NULL DEFAULT 0,
    reserve_price DECIMAL(10, 2) NULL,
    auction_start_time TIMESTAMP NULL,
    auction_end_time TIMESTAMP NULL,
    initial_end_time TIMESTAMP NULL,
    auction_stage VARCHAR(30) NOT NULL DEFAULT 'ACTIVE',
    stage_deadline TIMESTAMP NULL,
    reserve_decision_deadline TIMESTAMP NULL,
    winner_payment_deadline TIMESTAMP NULL,
    winner_due_at TIMESTAMP NULL,
    second_bidder_id INT NULL REFERENCES users(user_id),
    second_bidder_amount DECIMAL(10, 2) NULL,
    second_bidder_due_at TIMESTAMP NULL,
    locked_by INT NULL REFERENCES users(user_id),
    lock_expires_at TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE products
    ADD COLUMN IF NOT EXISTS shipping_info VARCHAR(150) NOT NULL DEFAULT 'Ücretsiz Kargo',
    ADD COLUMN IF NOT EXISTS is_approved BOOLEAN NOT NULL DEFAULT TRUE,
    ADD COLUMN IF NOT EXISTS is_hidden_by_moderation BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS is_rare_request BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS rare_approved BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS origin_country VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS origin VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS estimated_value DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS certificate_code VARCHAR(50) NULL,
    ADD COLUMN IF NOT EXISTS cert_revoked BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS cert_revoke_reason TEXT NULL,
    ADD COLUMN IF NOT EXISTS sale_type VARCHAR(20) NOT NULL DEFAULT 'direct',
    ADD COLUMN IF NOT EXISTS current_bid DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS highest_bidder_id INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS highest_max_bid DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS reserve_price DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS auction_start_time TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS auction_end_time TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS initial_end_time TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS auction_stage VARCHAR(30) NOT NULL DEFAULT 'ACTIVE',
    ADD COLUMN IF NOT EXISTS stage_deadline TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS reserve_decision_deadline TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS winner_payment_deadline TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS winner_due_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS second_bidder_id INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS second_bidder_amount DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS second_bidder_due_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS locked_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS lock_expires_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;

UPDATE products SET origin = origin_country WHERE origin IS NULL AND origin_country IS NOT NULL;
UPDATE products SET origin_country = origin WHERE origin_country IS NULL AND origin IS NOT NULL;
UPDATE products SET initial_end_time = auction_end_time WHERE sale_type = 'auction' AND initial_end_time IS NULL;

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

-- 3. ÜRÜN KİLİT BEKLEME SÜRESİ (COOLDOWN)
CREATE TABLE IF NOT EXISTS product_lock_cooldowns (
    cooldown_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    cooldown_until TIMESTAMP NOT NULL
);

-- 4. SEPET (CART_ITEMS)
CREATE TABLE IF NOT EXISTS cart_items (
    cart_item_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    quantity INT NOT NULL DEFAULT 1,
    agreed_price DECIMAL(10, 2) NULL,
    added_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(user_id, product_id)
);

-- 5. SİPARİŞLER VE SİPARİŞ KALEMLERİ (ORDERS & ORDER_ITEMS)
CREATE TABLE IF NOT EXISTS orders (
    order_id SERIAL PRIMARY KEY,
    buyer_id INT NOT NULL REFERENCES users(user_id),
    product_id INT NULL REFERENCES products(product_id),
    quantity INT NULL DEFAULT 1,
    total_price DECIMAL(10, 2) NULL,
    total_amount NUMERIC(10, 2) NULL,
    shipping_address TEXT NULL,
    status VARCHAR(100) NOT NULL DEFAULT 'Escrow (Güvende)',
    order_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ship_deadline TIMESTAMP NULL,
    tracking_no VARCHAR(100) NULL,
    tracking_number VARCHAR(100) NULL,
    cargo_company VARCHAR(100) NULL,
    shipped_at TIMESTAMP NULL,
    escrow_release_at TIMESTAMP NULL,
    shipping_timer_paused BOOLEAN NOT NULL DEFAULT FALSE,
    shipping_paused_at TIMESTAMP NULL,
    delivered_at TIMESTAMP NULL,
    completed_at TIMESTAMP NULL,
    escrow_released BOOLEAN NOT NULL DEFAULT FALSE,
    escrow_released_at TIMESTAMP NULL,
    commission_rate DECIMAL(5, 2) NOT NULL DEFAULT 8.00,
    commission_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    seller_net_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    sale_channel VARCHAR(20) NOT NULL DEFAULT 'direct'
);

ALTER TABLE orders
    ADD COLUMN IF NOT EXISTS product_id INT NULL REFERENCES products(product_id),
    ADD COLUMN IF NOT EXISTS quantity INT NULL DEFAULT 1,
    ADD COLUMN IF NOT EXISTS total_price DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS total_amount NUMERIC(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS shipping_address TEXT NULL,
    ADD COLUMN IF NOT EXISTS status VARCHAR(100) NOT NULL DEFAULT 'Escrow (Güvende)',
    ADD COLUMN IF NOT EXISTS order_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS ship_deadline TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS tracking_no VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS tracking_number VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS cargo_company VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS shipped_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS escrow_release_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS shipping_timer_paused BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS shipping_paused_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS delivered_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS completed_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS escrow_released BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS escrow_released_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS commission_rate DECIMAL(5, 2) NOT NULL DEFAULT 8.00,
    ADD COLUMN IF NOT EXISTS commission_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS seller_net_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS sale_channel VARCHAR(20) NOT NULL DEFAULT 'direct';

-- Uzun Türkçe durum metinlerinde 22001 hatasını önler ve İngilizce kayıtları Türkçeye eşitler
ALTER TABLE orders ALTER COLUMN status TYPE VARCHAR(100);
ALTER TABLE orders ALTER COLUMN total_price DROP NOT NULL;

UPDATE orders SET status = 'Tamamlandı' WHERE status = 'Completed';
UPDATE orders SET total_amount = total_price WHERE total_amount IS NULL AND total_price IS NOT NULL;
UPDATE orders SET total_price = total_amount WHERE total_price IS NULL AND total_amount IS NOT NULL;
UPDATE orders SET tracking_number = tracking_no WHERE tracking_number IS NULL AND tracking_no IS NOT NULL;
UPDATE orders SET tracking_no = tracking_number WHERE tracking_no IS NULL AND tracking_number IS NOT NULL;
UPDATE orders SET created_at = order_date WHERE created_at IS NULL AND order_date IS NOT NULL;
UPDATE orders SET completed_at = delivered_at WHERE completed_at IS NULL AND delivered_at IS NOT NULL;

CREATE TABLE IF NOT EXISTS order_items (
    order_item_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(product_id),
    quantity INT NOT NULL DEFAULT 1,
    unit_price NUMERIC(10, 2) NOT NULL DEFAULT 0
);

-- 6. PAZARLIK TEKLİFLERİ (OFFERS)
CREATE TABLE IF NOT EXISTS offers (
    offer_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    buyer_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    offered_price DECIMAL(10, 2) NULL,
    offer_amount DECIMAL(10, 2) NULL,
    counter_price DECIMAL(10, 2) NULL,
    round_count INT NOT NULL DEFAULT 1,
    last_offered_by INT NULL REFERENCES users(user_id),
    last_actor VARCHAR(20) NOT NULL DEFAULT 'buyer',
    status VARCHAR(30) NOT NULL DEFAULT 'pending',
    expires_at TIMESTAMP NULL,
    remaining_seconds INT NULL,
    reserved_until TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE offers
    ADD COLUMN IF NOT EXISTS offered_price DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS offer_amount DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS counter_price DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS round_count INT NOT NULL DEFAULT 1,
    ADD COLUMN IF NOT EXISTS last_offered_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS last_actor VARCHAR(20) NOT NULL DEFAULT 'buyer',
    ADD COLUMN IF NOT EXISTS status VARCHAR(30) NOT NULL DEFAULT 'pending',
    ADD COLUMN IF NOT EXISTS expires_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS remaining_seconds INT NULL,
    ADD COLUMN IF NOT EXISTS reserved_until TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;

UPDATE offers SET offer_amount = offered_price WHERE offer_amount IS NULL AND offered_price IS NOT NULL;
UPDATE offers SET offered_price = offer_amount WHERE offered_price IS NULL AND offer_amount IS NOT NULL;

CREATE OR REPLACE FUNCTION sync_offer_amounts() RETURNS TRIGGER AS $$
BEGIN
    IF NEW.offer_amount IS NULL AND NEW.offered_price IS NOT NULL THEN
        NEW.offer_amount := NEW.offered_price;
    ELSIF NEW.offered_price IS NULL AND NEW.offer_amount IS NOT NULL THEN
        NEW.offered_price := NEW.offer_amount;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_sync_offer_amounts ON offers;
CREATE TRIGGER trg_sync_offer_amounts
BEFORE INSERT OR UPDATE ON offers
FOR EACH ROW EXECUTE FUNCTION sync_offer_amounts();

-- 7. MÜZAYEDE PEYLERİ, TEMİNATLAR VE MEN KAYITLARI
CREATE TABLE IF NOT EXISTS bids (
    bid_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    bidder_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    bid_amount DECIMAL(10, 2) NOT NULL,
    max_auto_bid DECIMAL(10, 2) NULL,
    is_auto_bid BOOLEAN NOT NULL DEFAULT FALSE,
    is_suspicious BOOLEAN NOT NULL DEFAULT FALSE,
    suspicious_reason TEXT NULL,
    is_cancelled BOOLEAN NOT NULL DEFAULT FALSE,
    cancelled_by INT NULL REFERENCES users(user_id),
    cancelled_at TIMESTAMP NULL,
    bid_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE bids
    ADD COLUMN IF NOT EXISTS max_auto_bid DECIMAL(10, 2) NULL,
    ADD COLUMN IF NOT EXISTS is_auto_bid BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS is_suspicious BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS suspicious_reason TEXT NULL,
    ADD COLUMN IF NOT EXISTS is_cancelled BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS cancelled_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS cancelled_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS bid_time TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;

CREATE TABLE IF NOT EXISTS auction_deposits (
    deposit_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    deposit_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    amount DECIMAL(12, 2) NOT NULL DEFAULT 0,
    status VARCHAR(30) NOT NULL DEFAULT 'Blocked', -- 'Blocked', 'Released', 'Applied'
    decision_status VARCHAR(30) NULL,
    decided_by_admin_id INT NULL REFERENCES users(user_id),
    decided_at TIMESTAMP NULL,
    executed_by_admin_id INT NULL REFERENCES users(user_id),
    executed_at TIMESTAMP NULL,
    refunded_at TIMESTAMP NULL,
    decision_note TEXT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE auction_deposits
    ADD COLUMN IF NOT EXISTS deposit_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS amount DECIMAL(12, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS status VARCHAR(30) NOT NULL DEFAULT 'Blocked',
    ADD COLUMN IF NOT EXISTS decision_status VARCHAR(30) NULL,
    ADD COLUMN IF NOT EXISTS decided_by_admin_id INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS decided_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS executed_by_admin_id INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS executed_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS refunded_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS decision_note TEXT NULL,
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;

UPDATE auction_deposits SET amount = deposit_amount WHERE amount = 0 AND deposit_amount > 0;
UPDATE auction_deposits SET deposit_amount = amount WHERE deposit_amount = 0 AND amount > 0;

CREATE UNIQUE INDEX IF NOT EXISTS uq_auction_deposits_product_user
ON auction_deposits(product_id, user_id);

CREATE TABLE IF NOT EXISTS auction_bans (
    ban_id SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    banned_by INT NULL REFERENCES users(user_id),
    reason TEXT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(product_id, user_id)
);

-- 8. İADE VE ANLAŞMAZLIKLAR (DISPUTES)
CREATE TABLE IF NOT EXISTS disputes (
    dispute_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id) ON DELETE CASCADE,
    buyer_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    dispute_type VARCHAR(50) NOT NULL DEFAULT 'PRE_RELEASE',
    reason VARCHAR(150) NOT NULL,
    description TEXT NOT NULL,
    evidence_path VARCHAR(255) NULL,
    seller_response TEXT NULL,
    seller_evidence_path VARCHAR(255) NULL,
    seller_response_deadline TIMESTAMP NULL,
    return_tracking_number VARCHAR(100) NULL,
    return_delivery_deadline TIMESTAMP NULL,
    auction_admin_id INT NULL REFERENCES users(user_id),
    auction_admin_opinion TEXT NULL,
    auction_admin_reviewed_at TIMESTAMP NULL,
    curator_admin_opinion TEXT NULL,
    accounting_admin_opinion TEXT NULL,
    buyer_refund_pct INT NOT NULL DEFAULT 100,
    buyer_refund_percent DECIMAL(5, 2) NOT NULL DEFAULT 0,
    buyer_refund_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    seller_release_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    seller_payout_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    clawback_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    proposed_decision TEXT NULL,
    final_decision VARCHAR(100) NULL,
    resolution_type VARCHAR(50) NULL,
    admin_decision TEXT NULL,
    admin_note TEXT NULL,
    decided_by INT NULL REFERENCES users(user_id),
    decided_by_admin_id INT NULL REFERENCES users(user_id),
    decided_at TIMESTAMP NULL,
    executed_by INT NULL REFERENCES users(user_id),
    executed_by_admin_id INT NULL REFERENCES users(user_id),
    executed_at TIMESTAMP NULL,
    resolved_by INT NULL REFERENCES users(user_id),
    resolved_at TIMESTAMP NULL,
    status VARCHAR(100) NOT NULL DEFAULT 'OPEN',
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE disputes
    ADD COLUMN IF NOT EXISTS dispute_type VARCHAR(50) NOT NULL DEFAULT 'PRE_RELEASE',
    ADD COLUMN IF NOT EXISTS seller_evidence_path VARCHAR(255) NULL,
    ADD COLUMN IF NOT EXISTS seller_response_deadline TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS return_tracking_number VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS return_delivery_deadline TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS auction_admin_id INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS auction_admin_opinion TEXT NULL,
    ADD COLUMN IF NOT EXISTS auction_admin_reviewed_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS curator_admin_opinion TEXT NULL,
    ADD COLUMN IF NOT EXISTS accounting_admin_opinion TEXT NULL,
    ADD COLUMN IF NOT EXISTS buyer_refund_pct INT NOT NULL DEFAULT 100,
    ADD COLUMN IF NOT EXISTS buyer_refund_percent DECIMAL(5, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS buyer_refund_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS seller_release_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS seller_payout_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS clawback_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS proposed_decision TEXT NULL,
    ADD COLUMN IF NOT EXISTS final_decision VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS resolution_type VARCHAR(50) NULL,
    ADD COLUMN IF NOT EXISTS admin_note TEXT NULL,
    ADD COLUMN IF NOT EXISTS decided_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS decided_by_admin_id INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS decided_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS executed_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS executed_by_admin_id INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS executed_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS resolved_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS resolved_at TIMESTAMP NULL,
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;

ALTER TABLE disputes ALTER COLUMN status TYPE VARCHAR(100);

-- 9. MAĞAZA BAŞVURULARI (SELLER_APPLICATIONS)
CREATE TABLE IF NOT EXISTS seller_applications (
    application_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    store_name VARCHAR(150) NOT NULL,
    tax_or_id_no VARCHAR(50) NOT NULL,
    iban VARCHAR(34) NOT NULL,
    description TEXT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'PENDING',
    rejection_reason TEXT NULL,
    reviewed_by INT NULL REFERENCES users(user_id),
    reviewed_at TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE seller_applications
    ADD COLUMN IF NOT EXISTS rejection_reason TEXT NULL,
    ADD COLUMN IF NOT EXISTS reviewed_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS reviewed_at TIMESTAMP NULL;

-- 10. FAVORİLER, MAĞAZA TAKİP, MESAJLAR, YORUMLAR VE ŞİKAYETLER
CREATE TABLE IF NOT EXISTS favorites (
    favorite_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(user_id, product_id)
);

CREATE TABLE IF NOT EXISTS seller_followers (
    follow_id SERIAL PRIMARY KEY,
    follower_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(follower_id, seller_id)
);

CREATE TABLE IF NOT EXISTS messages (
    message_id SERIAL PRIMARY KEY,
    sender_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    receiver_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    product_id INT NULL REFERENCES products(product_id) ON DELETE SET NULL,
    order_id INT NULL REFERENCES orders(order_id) ON DELETE SET NULL,
    content TEXT NULL,
    message_text TEXT NULL,
    is_read BOOLEAN NOT NULL DEFAULT FALSE,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_by INT NULL REFERENCES users(user_id),
    deleted_at TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE messages
    ADD COLUMN IF NOT EXISTS product_id INT NULL REFERENCES products(product_id) ON DELETE SET NULL,
    ADD COLUMN IF NOT EXISTS order_id INT NULL REFERENCES orders(order_id) ON DELETE SET NULL,
    ADD COLUMN IF NOT EXISTS content TEXT NULL,
    ADD COLUMN IF NOT EXISTS message_text TEXT NULL,
    ADD COLUMN IF NOT EXISTS is_read BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS deleted_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMP NULL;

UPDATE messages SET content = message_text WHERE content IS NULL AND message_text IS NOT NULL;
UPDATE messages SET message_text = content WHERE message_text IS NULL AND content IS NOT NULL;

CREATE TABLE IF NOT EXISTS seller_reviews (
    review_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id) ON DELETE CASCADE,
    buyer_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    product_id INT NULL REFERENCES products(product_id) ON DELETE SET NULL,
    rating INT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment TEXT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(order_id, buyer_id)
);

CREATE TABLE IF NOT EXISTS reports (
    report_id SERIAL PRIMARY KEY,
    reporter_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    target_type VARCHAR(50) NOT NULL,
    target_id INT NOT NULL,
    target_summary VARCHAR(255) NULL,
    reason_category VARCHAR(150) NULL,
    reason VARCHAR(150) NULL,
    description TEXT NOT NULL,
    evidence_note TEXT NULL,
    evidence_info TEXT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'OPEN',
    admin_note TEXT NULL,
    reviewed_by INT NULL REFERENCES users(user_id),
    resolved_at TIMESTAMP NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE reports
    ADD COLUMN IF NOT EXISTS target_summary VARCHAR(255) NULL,
    ADD COLUMN IF NOT EXISTS reason_category VARCHAR(150) NULL,
    ADD COLUMN IF NOT EXISTS reason VARCHAR(150) NULL,
    ADD COLUMN IF NOT EXISTS evidence_note TEXT NULL,
    ADD COLUMN IF NOT EXISTS evidence_info TEXT NULL,
    ADD COLUMN IF NOT EXISTS admin_note TEXT NULL,
    ADD COLUMN IF NOT EXISTS reviewed_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS resolved_at TIMESTAMP NULL;

ALTER TABLE reports ALTER COLUMN reason DROP NOT NULL;
UPDATE reports SET reason_category = reason WHERE reason_category IS NULL AND reason IS NOT NULL;
UPDATE reports SET evidence_note = evidence_info WHERE evidence_note IS NULL AND evidence_info IS NOT NULL;

-- 11. SATICI FİNANS (ÖDEME TALEPLERİ & İADE MAHSUBU)
CREATE TABLE IF NOT EXISTS seller_payouts (
    payout_id SERIAL PRIMARY KEY,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    amount DECIMAL(10, 2) NULL DEFAULT 0,
    requested_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    iban VARCHAR(34) NULL,
    iban_snapshot VARCHAR(34) NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'PENDING', -- 'PENDING', 'FROZEN_SUSPENDED', 'PAID', 'REJECTED'
    note TEXT NULL,
    processed_by INT NULL REFERENCES users(user_id),
    requested_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    processed_at TIMESTAMP NULL
);

ALTER TABLE seller_payouts
    ADD COLUMN IF NOT EXISTS amount DECIMAL(10, 2) NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS requested_amount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS iban VARCHAR(34) NULL,
    ADD COLUMN IF NOT EXISTS iban_snapshot VARCHAR(34) NULL,
    ADD COLUMN IF NOT EXISTS note TEXT NULL,
    ADD COLUMN IF NOT EXISTS processed_by INT NULL REFERENCES users(user_id),
    ADD COLUMN IF NOT EXISTS requested_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS processed_at TIMESTAMP NULL;

ALTER TABLE seller_payouts ALTER COLUMN amount DROP NOT NULL;
ALTER TABLE seller_payouts ALTER COLUMN iban DROP NOT NULL;
UPDATE seller_payouts SET requested_amount = amount WHERE requested_amount = 0 AND amount IS NOT NULL AND amount > 0;
UPDATE seller_payouts SET iban_snapshot = iban WHERE iban_snapshot IS NULL AND iban IS NOT NULL;

CREATE TABLE IF NOT EXISTS seller_clawbacks (
    clawback_id SERIAL PRIMARY KEY,
    seller_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    order_id INT NULL REFERENCES orders(order_id) ON DELETE SET NULL,
    amount DECIMAL(10, 2) NOT NULL,
    reason TEXT NOT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'DEDUCTED',
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 12. BİLDİRİMLER, İHLALLER, DENETİM KAYITLARI & SİSTEM PARAMETRELERİ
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

CREATE TABLE IF NOT EXISTS violation_logs (
    violation_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    role_context VARCHAR(20) NOT NULL, -- 'BUYER' | 'SELLER'
    violation_type VARCHAR(50) NOT NULL,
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
    description TEXT NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS audit_logs (
    log_id SERIAL PRIMARY KEY,
    admin_id INT NULL REFERENCES users(user_id),
    admin_name VARCHAR(100) NULL,
    admin_role VARCHAR(50) NULL,
    admin_sub_role VARCHAR(50) NULL,
    action_type VARCHAR(100) NOT NULL,
    target_info VARCHAR(255) NOT NULL,
    details TEXT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE audit_logs
    ADD COLUMN IF NOT EXISTS admin_name VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS admin_role VARCHAR(50) NULL,
    ADD COLUMN IF NOT EXISTS admin_sub_role VARCHAR(50) NULL,
    ADD COLUMN IF NOT EXISTS details TEXT NULL;

CREATE TABLE IF NOT EXISTS system_parameters (
    param_key VARCHAR(64) PRIMARY KEY,
    param_value VARCHAR(64) NOT NULL,
    data_type VARCHAR(20) NOT NULL DEFAULT 'INT',
    category VARCHAR(30) NOT NULL,
    owner_role VARCHAR(30) NOT NULL,
    description TEXT NOT NULL,
    updated_by INT NULL REFERENCES users(user_id),
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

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

-- FİNANS & KOMİSYON
('COMMISSION_RATE_STANDARD', '8.00', 'DECIMAL', 'FINANS', 'MUHASEBE', 'Standart ürün platform komisyon oranı (%)'),
('COMMISSION_RATE_AUCTION', '12.00', 'DECIMAL', 'FINANS', 'MUHASEBE', 'Müzayede satışı komisyon oranı (%)'),
('PLATFORM_COMMISSION_RATE', '8.00', 'DECIMAL', 'FINANS', 'MUHASEBE', 'Standart ürün platform komisyon oranı (%)'),
('AUCTION_COMMISSION_RATE', '12.00', 'DECIMAL', 'FINANS', 'MUHASEBE', 'Müzayede satışı komisyon oranı (%)'),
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

-- 13. ÖRNEK BAŞLANGIÇ VERİLERİ (SEED DATA)
INSERT INTO users (full_name, email, password_hash, role, seller_status, store_name, iban, iban_status) VALUES
('Genel Yönetici', 'admin@retrolab.com', '1234', 'SuperAdmin', 'Approved', 'RetroLab Merkez', 'TR000000000000000000000001', 'APPROVED'),
('Zeynep Eksper', 'eksper@retrolab.com', '1234', 'CuratorAdmin', 'None', NULL, NULL, 'NONE'),
('Murat Müzayede', 'muzayede@retrolab.com', '1234', 'AuctionAdmin', 'None', NULL, NULL, 'NONE'),
('Selin Muhasebe', 'muhasebe@retrolab.com', '1234', 'AccountingAdmin', 'None', NULL, NULL, 'NONE'),
('Can Moderasyon', 'moderasyon@retrolab.com', '1234', 'ModerationAdmin', 'None', NULL, NULL, 'NONE'),
('Ahmet Antikacı', 'satici@retrolab.com', '1234', 'User', 'Approved', 'Kadıköy Antika Evi', 'TR120006200000001234567890', 'APPROVED'),
('Kerim Koleksiyoner', 'alici@retrolab.com', '1234', 'User', 'None', NULL, NULL, 'NONE')
ON CONFLICT (email) DO NOTHING;

INSERT INTO products (
    seller_id, title, description, category, price, stock,
    is_rare_request, rare_approved, origin_country, origin, estimated_value, certificate_code
)
SELECT
    u.user_id,
    v.title,
    v.description,
    v.category,
    v.price,
    v.stock,
    v.is_rare_request,
    v.rare_approved,
    v.origin_country,
    v.origin_country,
    v.estimated_value,
    v.certificate_code
FROM (
    VALUES
        ('1920 Model Kurmalı Cep Saati', 'Gümüş kasa, çalışır durumda koleksiyonluk cep saati.', 'Saat & Aksesuar', 14500.00, 1, TRUE, TRUE, 'İsviçre', 18000.00, 'RL-CERT-1920-884'),
        ('Bakır İşlemeli Osmanlı Kahve Cezvesi', 'El dövmesi, dönem işi antika cezve.', 'Ev & Dekorasyon', 3200.00, 1, TRUE, FALSE, 'Anadolu', 4500.00, NULL),
        ('1985 Retro Walkman Kasetçalar', 'Temiz kondisyonda nostaljik müzik çalar.', 'Elektronik', 1850.00, 3, FALSE, FALSE, 'Japonya', NULL, NULL)
) AS v(title, description, category, price, stock, is_rare_request, rare_approved, origin_country, estimated_value, certificate_code)
CROSS JOIN (
    SELECT user_id FROM users WHERE email = 'satici@retrolab.com' LIMIT 1
) AS u
WHERE NOT EXISTS (
    SELECT 1 FROM products p WHERE p.seller_id = u.user_id AND p.title = v.title
);











-- ============================================================================
-- RETROLAB 8 TEST SENARYOSU DOĞRULAMA SORGULARI & BEKLENEN ÇIKTILAR
-- ============================================================================

-- [SENARYO 1] Mağaza Başvurusu & Satıcı Yetkilendirme Kontrolü
SELECT u.user_id, u.full_name, u.email, u.seller_status, u.store_name, u.iban_status,
       sa.application_id, sa.tax_or_id_no, sa.status AS basvuru_durumu
FROM users u
LEFT JOIN seller_applications sa ON u.user_id = sa.user_id
WHERE u.seller_status != 'None' OR sa.application_id IS NOT NULL
ORDER BY u.user_id;
-- BEKLENEN ÇIKTI:
-- Başvurusu onaylanan satıcılarda seller_status = 'Approved', store_name dolu
-- ve seller_applications.status = 'APPROVED' görünmelidir.


-- [SENARYO 2] Sabit Fiyatlı / Müzayede Ürün & Nadir Eser Sertifika Kontrolü
SELECT p.product_id, p.title, p.sale_type, p.price, p.stock,
       p.is_rare_request, p.rare_approved, p.certificate_code
FROM products p
ORDER BY p.product_id DESC;
-- BEKLENEN ÇIKTI:
-- Standart ürünlerde sale_type = 'direct', müzayedelerde 'auction' olmalı;
-- nadir eser onayı verilen ürünlerde rare_approved = TRUE ve certificate_code dolu (örn. RL-CERT-...) gelmelidir.


-- [SENARYO 3] Sepet Kilidi (Lock) & Escrow Sipariş Oluşturma Kontrolü
SELECT o.order_id, u.full_name AS alici, p.title AS urun,
       oi.quantity, oi.unit_price, (oi.quantity * oi.unit_price) AS toplam_tutar,
       o.status, o.shipping_address, o.ship_deadline
FROM orders o
JOIN users u ON o.buyer_id = u.user_id
JOIN order_items oi ON o.order_id = oi.order_id
JOIN products p ON oi.product_id = p.product_id
ORDER BY o.order_id DESC;
-- BEKLENEN ÇIKTI:
-- Yeni verilen sipariş status = 'Escrow (Güvende)' olarak görünmeli,
-- shipping_address dolu olmalı ve ilgili ürünün products.stock değeri sipariş adedi kadar düşmüş olmalıdır.


-- [SENARYO 4] Pazarlık Teklifleri & 24 Saatlik Rezervasyon Kontrolü
SELECT ofr.offer_id, p.title AS urun, u.full_name AS alici,
       p.price AS liste_fiyati,
       COALESCE(ofr.counter_price, ofr.offer_amount) AS anlasilan_fiyat,
       ofr.round_count, ofr.status, ofr.reserved_until
FROM offers ofr
JOIN products p ON ofr.product_id = p.product_id
JOIN users u ON ofr.buyer_id = u.user_id
ORDER BY ofr.offer_id DESC;
-- BEKLENEN ÇIKTI:
-- Kabul edilen tekliflerde status = 'accepted' ve reserved_until 24 saat ileriye ayarlı olmalı;
-- satın alma tamamlandıktan sonra status = 'used' ve sipariş fiyatı anlasilan_fiyat ile birebir eşleşmelidir.


-- [SENARYO 5] Canlı Müzayede, Otomatik Pey & %10 Katılım Teminatı Kontrolü
SELECT p.product_id, p.title, p.price AS baslangic, p.current_bid, p.highest_max_bid,
       u.full_name AS lider_teklif_sahibi, p.auction_stage,
       ad.deposit_amount, ad.status AS teminat_durumu
FROM products p
LEFT JOIN users u ON p.highest_bidder_id = u.user_id
LEFT JOIN auction_deposits ad ON p.product_id = ad.product_id AND ad.user_id = p.highest_bidder_id
WHERE p.sale_type = 'auction'
ORDER BY p.product_id DESC;
-- BEKLENEN ÇIKTI:
-- current_bid güncel görünen peyi, highest_max_bid gizli otomatik üst limiti göstermeli;
-- katılımcı için auction_deposits tablosunda başlangıç fiyatının %10'u kadar 'Blocked' teminat kaydı bulunmalıdır.


-- [SENARYO 6] Kargo Girişi, Teslimat Onayı & Satıcı Net Kazanç / Komisyon Özeti
SELECT COALESCE(NULLIF(u.store_name, ''), u.full_name) AS magaza,
       o.order_id, p.title, o.tracking_number, o.status,
       ROUND((oi.quantity * oi.unit_price)::numeric, 2) AS brut_tutar,
       ROUND(((oi.quantity * oi.unit_price) * (CASE WHEN p.sale_type = 'auction' THEN 0.88 ELSE 0.92 END))::numeric, 2) AS satici_net_kazanc
FROM orders o
JOIN order_items oi ON o.order_id = oi.order_id
JOIN products p ON oi.product_id = p.product_id
JOIN users u ON p.seller_id = u.user_id
WHERE o.status NOT LIKE 'İptal%'
ORDER BY o.order_id DESC;
-- BEKLENEN ÇIKTI:
-- Tüm tamamlanmış siparişler tek tip 'Tamamlandı' görünmeli (İngilizce 'Completed' kalmamalı);
-- standart satışlarda %8, müzayede satışlarında %12 komisyon düşülmüş net tutar hesaplanmalıdır.


-- [SENARYO 7] Anlaşmazlık / İade, Dört Göz Kararı & Mahsup (Clawback) Kontrolü
SELECT d.dispute_id, d.order_id, o.status AS siparis_durumu,
       d.dispute_type, d.status AS dosya_durumu,
       d.buyer_refund_percent, d.buyer_refund_amount, d.clawback_amount,
       d.decided_by_admin_id AS ilk_onay_admin, d.executed_by_admin_id AS ikinci_onay_admin
FROM disputes d
JOIN orders o ON d.order_id = o.order_id
ORDER BY d.dispute_id DESC;
-- BEKLENEN ÇIKTI:
-- İki farklı admin (decided_by_admin_id != executed_by_admin_id) onayından sonra dosya kapanmalı;
-- PRE_RELEASE (Escrow) iadelerde clawback_amount = 0, POST_RELEASE (teslim sonrası) iadelerde clawback_amount > 0 olmalıdır.


-- [SENARYO 8] IBAN Ödeme Talepleri (Payout) & Admin Denetim Kayıtları (Audit Logs)
SELECT sp.payout_id, u.store_name, sp.requested_amount, sp.iban_snapshot, sp.status, sp.processed_at
FROM seller_payouts sp
JOIN users u ON sp.seller_id = u.user_id
ORDER BY sp.payout_id DESC;

SELECT log_id, admin_name, admin_role, action_type, target_info, created_at
FROM audit_logs
ORDER BY log_id DESC
LIMIT 20;
-- BEKLENEN ÇIKTI:
-- Onaylanan satıcı IBAN ödemeleri seller_payouts.status = 'PAID' görünmeli;
-- Admin panelinde yapılan tüm onay, sertifika ve hakem kararları audit_logs tablosunda tarih ve admin rolüyle kayıtlı olmalıdır.
