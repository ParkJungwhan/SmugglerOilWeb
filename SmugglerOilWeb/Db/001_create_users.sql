create table if not exists users (
    id bigserial primary key,
    email text not null unique,
    password_hash text not null,
    first_name text not null,
    last_name text not null,
    created_at timestamptz not null default now()
);
