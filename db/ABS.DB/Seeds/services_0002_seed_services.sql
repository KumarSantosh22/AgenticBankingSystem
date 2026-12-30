INSERT INTO public.services (
	id,
	name,
	category,
	description,
	monthly_fee,
	currency,
	is_active,
	created_by,
	created_at,
	modified_by,
	modified_at,
	is_deleted,
	deleted_on
)
VALUES
	(
		'20000000-0000-0000-0000-000000000001',
		'Premium Savings',
		'Accounts',
		'Premium savings account service',
		0.00,
		'USD',
		TRUE,
		'system',
		NOW() AT TIME ZONE 'UTC',
		'system',
		NOW() AT TIME ZONE 'UTC',
		FALSE,
		NULL
	),
	(
		'20000000-0000-0000-0000-000000000002',
		'International Transfers',
		'Payments',
		'International money transfer service',
		5.00,
		'USD',
		TRUE,
		'system',
		NOW() AT TIME ZONE 'UTC',
		'system',
		NOW() AT TIME ZONE 'UTC',
		FALSE,
		NULL
	)
ON CONFLICT (id) DO NOTHING;
