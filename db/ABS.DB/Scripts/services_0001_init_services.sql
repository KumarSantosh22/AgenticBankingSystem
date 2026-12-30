CREATE TABLE IF NOT EXISTS public.services (
	id UUID PRIMARY KEY,
	name VARCHAR(100) NOT NULL,
	category VARCHAR(50) NOT NULL,
	description VARCHAR(500),
	monthly_fee NUMERIC(18, 2) NOT NULL DEFAULT 0,
	currency VARCHAR(3) NOT NULL,
	is_active BOOLEAN NOT NULL DEFAULT TRUE,
	created_by VARCHAR(100),
	created_at TIMESTAMP NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
	modified_by VARCHAR(100),
	modified_at TIMESTAMP NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
	is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
	deleted_on TIMESTAMP NULL
);

CREATE INDEX IF NOT EXISTS idx_services_category_active
	ON public.services (category, is_active);

CREATE INDEX IF NOT EXISTS idx_services_not_deleted
	ON public.services (id)
	WHERE is_deleted = FALSE;
