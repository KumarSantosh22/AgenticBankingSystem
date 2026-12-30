CREATE TABLE IF NOT EXISTS public.transactions (
	id UUID PRIMARY KEY,
	account_id UUID NOT NULL,
	amount NUMERIC(18, 2) NOT NULL,
	currency VARCHAR(10) NOT NULL,
	transaction_type VARCHAR(50) NOT NULL,
	status VARCHAR(50) NOT NULL,
	description VARCHAR(500),
	transaction_date TIMESTAMP NOT NULL,
	created_by VARCHAR(100),
	created_at TIMESTAMP NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
	modified_by VARCHAR(100),
	modified_at TIMESTAMP NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
	is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
	deleted_on TIMESTAMP NULL
);

CREATE INDEX IF NOT EXISTS idx_transactions_account_date
	ON public.transactions (account_id, transaction_date);

CREATE INDEX IF NOT EXISTS idx_transactions_not_deleted
	ON public.transactions (id)
	WHERE is_deleted = FALSE;
