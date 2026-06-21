-- Run this in your Supabase SQL Editor before using the app.
-- Then create users in Authentication and insert matching profile rows.

create table if not exists profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  email text not null,
  full_name text not null,
  role text not null check (role in ('admin', 'staff')),
  created_at timestamptz default now()
);

create table if not exists products (
  id uuid primary key default gen_random_uuid(),
  name text not null,
  category text not null default 'Plants',
  sku text,
  price numeric(10,2) not null,
  stock_quantity int not null default 0,
  low_stock_threshold int not null default 5,
  is_active boolean default true,
  created_at timestamptz default now()
);

create table if not exists customers (
  id uuid primary key default gen_random_uuid(),
  name text not null,
  phone text,
  email text,
  notes text,
  created_at timestamptz default now()
);

create table if not exists sales (
  id uuid primary key default gen_random_uuid(),
  customer_id uuid references customers(id),
  staff_id uuid references profiles(id),
  subtotal numeric(10,2) not null,
  tax numeric(10,2) not null default 0,
  total numeric(10,2) not null,
  payment_method text not null check (payment_method in ('cash', 'card')),
  amount_tendered numeric(10,2),
  change_given numeric(10,2),
  created_at timestamptz default now()
);

create table if not exists sale_items (
  id uuid primary key default gen_random_uuid(),
  sale_id uuid references sales(id) on delete cascade,
  product_id uuid references products(id),
  product_name text not null,
  unit_price numeric(10,2) not null,
  quantity int not null,
  line_total numeric(10,2) not null
);

alter table profiles enable row level security;
alter table products enable row level security;
alter table customers enable row level security;
alter table sales enable row level security;
alter table sale_items enable row level security;

create policy "profiles_select_own" on profiles for select to authenticated using (auth.uid() = id);
create policy "profiles_select_all" on profiles for select to authenticated using (true);

create policy "products_select" on products for select to authenticated using (true);
create policy "products_insert" on products for insert to authenticated
  with check (exists (select 1 from profiles where id = auth.uid() and role = 'admin'));
create policy "products_update" on products for update to authenticated using (true);
create policy "products_delete" on products for delete to authenticated
  using (exists (select 1 from profiles where id = auth.uid() and role = 'admin'));

create policy "customers_all" on customers for all to authenticated using (true) with check (true);

create policy "sales_all" on sales for all to authenticated using (true) with check (true);
create policy "sale_items_all" on sale_items for all to authenticated using (true) with check (true);

-- Sample products (optional)
insert into products (name, category, sku, price, stock_quantity, low_stock_threshold) values
  ('Monstera Deliciosa', 'Plants', 'PLT-001', 24.99, 15, 5),
  ('Snake Plant', 'Plants', 'PLT-002', 18.50, 20, 5),
  ('Ceramic Pot (6")', 'Pots', 'POT-001', 12.00, 30, 10),
  ('Potting Mix (20L)', 'Soil', 'SOL-001', 14.99, 25, 8),
  ('Watering Can', 'Accessories', 'ACC-001', 16.00, 12, 4);

-- After creating auth users in Supabase Dashboard, add profiles like:
-- insert into profiles (id, email, full_name, role) values
--   ('USER-UUID-FROM-AUTH', 'admin@nursery.com', 'Admin User', 'admin'),
--   ('USER-UUID-FROM-AUTH', 'staff@nursery.com', 'Staff User', 'staff');
