CREATE TABLE IF NOT EXISTS __efmigrationshistory (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___efmigrationshistory PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127043420_Initial') THEN
    CREATE TABLE users (
        user_id uuid NOT NULL,
        name text NOT NULL,
        CONSTRAINT pk_users PRIMARY KEY (user_id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127043420_Initial') THEN
    CREATE TABLE bots (
        bot_id uuid NOT NULL,
        name character varying(50) NOT NULL,
        symbol character varying(20) NOT NULL,
        time character varying(100) NOT NULL,
        status integer NOT NULL,
        owner_id uuid NOT NULL,
        CONSTRAINT pk_bots PRIMARY KEY (bot_id),
        CONSTRAINT fk_bots_users_owner_id FOREIGN KEY (owner_id) REFERENCES users (user_id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127043420_Initial') THEN
    CREATE INDEX ix_bots_owner_id ON bots (owner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127043420_Initial') THEN
    INSERT INTO __efmigrationshistory (migration_id, product_version)
    VALUES ('20251127043420_Initial', '9.0.11');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127063913_AllWallets') THEN
    CREATE TABLE wallet (
        wallet_id uuid NOT NULL,
        symbol character varying(20) NOT NULL,
        amount numeric NOT NULL,
        available_amount numeric NOT NULL,
        bot_id uuid,
        user_id uuid,
        CONSTRAINT pk_wallet PRIMARY KEY (wallet_id),
        CONSTRAINT fk_wallet_bots_bot_id FOREIGN KEY (bot_id) REFERENCES bots (bot_id),
        CONSTRAINT fk_wallet_users_user_id FOREIGN KEY (user_id) REFERENCES users (user_id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127063913_AllWallets') THEN
    CREATE INDEX ix_wallet_bot_id ON wallet (bot_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127063913_AllWallets') THEN
    CREATE INDEX ix_wallet_user_id ON wallet (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __efmigrationshistory WHERE "migration_id" = '20251127063913_AllWallets') THEN
    INSERT INTO __efmigrationshistory (migration_id, product_version)
    VALUES ('20251127063913_AllWallets', '9.0.11');
    END IF;
END $EF$;
COMMIT;

