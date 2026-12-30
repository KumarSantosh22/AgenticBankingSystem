-- Create Table
CREATE TABLE IF NOT EXISTS public.accounts (
    id UUID PRIMARY KEY,
    appuser_id UUID NOT NULL,
    account_number VARCHAR(50) NOT NULL UNIQUE,
    balance BIGINT NOT NULL DEFAULT 0,
    currency VARCHAR(10) NOT NULL,
    account_type VARCHAR(50),

    -- IAuditable (UTC)
    created_by VARCHAR(100),
    created_at TIMESTAMP NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    modified_by VARCHAR(100),
    modified_at TIMESTAMP NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),

    -- ISoftDeletable (UTC)
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_on TIMESTAMP NULL
);

-- Create Indexes
CREATE INDEX IF NOT EXISTS idx_accounts_appuser_id ON accounts.accounts (appuser_id);
CREATE INDEX IF NOT EXISTS idx_accounts_not_deleted ON accounts.accounts (id) WHERE is_deleted = FALSE;