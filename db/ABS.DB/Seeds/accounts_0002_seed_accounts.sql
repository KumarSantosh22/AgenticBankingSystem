INSERT INTO public.accounts (
    id,
    appuser_id,
    account_number,
    balance,
    currency,
    account_type,
    created_by,
    created_at,
    modified_by,
    modified_at,
    is_deleted,
    deleted_on
)
VALUES (
    '11111111-1111-1111-1111-111111111111',
    'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
    'ACC-100001',
    500000,
    'USD',
    'Savings',
    'system',
    NOW() AT TIME ZONE 'UTC',
    'system',
    NOW() AT TIME ZONE 'UTC',
    FALSE,
    NULL
)
ON CONFLICT (account_number) DO NOTHING;