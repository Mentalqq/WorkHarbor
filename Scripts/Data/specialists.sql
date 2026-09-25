--
-- PostgreSQL database dump
--

\restrict workharbor

-- Dumped from database version 17.11 (Debian 17.11-1.pgdg13+2)
-- Dumped by pg_dump version 17.11 (Debian 17.11-1.pgdg13+2)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Data for Name: specialist_profiles; Type: TABLE DATA; Schema: specialists; Owner: -
--



--
-- Data for Name: availability_windows; Type: TABLE DATA; Schema: specialists; Owner: -
--



--
-- Data for Name: trades; Type: TABLE DATA; Schema: specialists; Owner: -
--

INSERT INTO specialists.trades (id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing', 'Plumbing', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.trades (id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical', 'Electrical', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.trades (id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7703-8dcf-3be82c467559', 'cleaning', 'Cleaning', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.trades (id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-778f-8439-e68c97a67d67', 'handyman', 'Handyman', 6, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.trades (id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7791-b195-d23843ee1b63', 'carpentry', 'Carpentry', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.trades (id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c16-a1e7-e01e58706adc', 'painting', 'Painting', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.trades (id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c5c-920f-1af3bb868494', 'hvac', 'HVAC', 7, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;


--
-- Data for Name: catalog_services; Type: TABLE DATA; Schema: specialists; Owner: -
--

INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f00-7568-801a-744fcd79654c', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.kitchen-sink-installation', 'Kitchen sink installation', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-707f-99f7-99fecb110741', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.leak-diagnosis-and-repair', 'Leak diagnosis and repair', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-7250-9ffe-eacd96649a90', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.pipe-installation', 'Pipe installation', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-7252-a182-369bfd81b43f', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.water-heater-installation', 'Water heater installation', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-7547-a9b1-c83676f3d418', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.water-pressure-diagnostics', 'Water pressure diagnostics', 9, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-78bd-ba76-05c7ff406030', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.boiler-maintenance', 'Boiler maintenance', 10, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-7925-a9dc-8fa7923b508c', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.drain-cleaning', 'Drain cleaning', 8, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-794e-8819-048f7832c249', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.faucet-replacement', 'Faucet replacement', 7, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-7a4b-a402-30eaef21eece', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.toilet-repair', 'Toilet repair', 6, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f09-7c2e-8aba-f83c99bf29c6', '01a0d7b1-1ef6-76cd-9529-f41945ca4d9b', 'plumbing.leak-repair-per-visit', 'Leak repair (per visit)', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7028-9dcf-ffb18b474d0c', '01a0d7b1-1f0a-7c5c-920f-1af3bb868494', 'hvac.heating-repair', 'Heating repair', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7092-a7e1-d217ae7606f7', '01a0d7b1-1f0a-7791-b195-d23843ee1b63', 'carpentry.floor-repair', 'Floor repair', 6, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-71bf-927c-12053c8ac75a', '01a0d7b1-1f0a-778f-8439-e68c97a67d67', 'handyman.door-lock-replacement', 'Door lock replacement', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7341-b948-52fbccfaa3c3', '01a0d7b1-1f0a-778f-8439-e68c97a67d67', 'handyman.picture-hanging', 'Picture hanging', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7407-a361-a231347a12a5', '01a0d7b1-1f0a-7703-8dcf-3be82c467559', 'cleaning.deep-cleaning', 'Deep cleaning', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-74dc-a85b-4ccee2c2adc6', '01a0d7b1-1f0a-7c5c-920f-1af3bb868494', 'hvac.air-conditioner-servicing', 'Air conditioner servicing', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-758c-9584-121eaa0bce79', '01a0d7b1-1f0a-7791-b195-d23843ee1b63', 'carpentry.custom-furniture', 'Custom furniture', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-75ba-bf2f-4e580f9b4c60', '01a0d7b1-1f0a-7c16-a1e7-e01e58706adc', 'painting.surface-preparation', 'Surface preparation', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-76f7-8722-a91096ea9e8b', '01a0d7b1-1f0a-7791-b195-d23843ee1b63', 'carpentry.cabinet-repair', 'Cabinet repair', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7710-b1ba-92cad7e89942', '01a0d7b1-1f0a-7c16-a1e7-e01e58706adc', 'painting.ceiling-painting', 'Ceiling painting', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-77e4-8dc3-357136efdd69', '01a0d7b1-1f0a-778f-8439-e68c97a67d67', 'handyman.furniture-assembly', 'Furniture assembly', 6, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7815-aa64-0a743b392d12', '01a0d7b1-1f0a-778f-8439-e68c97a67d67', 'handyman.tv-mounting', 'TV mounting', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-78b7-9294-10a3bea51ef9', '01a0d7b1-1f0a-7703-8dcf-3be82c467559', 'cleaning.window-cleaning', 'Window cleaning', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7926-b3e8-a63bb05af0ec', '01a0d7b1-1f0a-7c16-a1e7-e01e58706adc', 'painting.furniture-painting', 'Furniture painting', 6, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-799d-8982-471e11246463', '01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical.ceiling-fan-installation', 'Ceiling fan installation', 6, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-79bb-bb2c-c636cd0d80e4', '01a0d7b1-1f0a-7c5c-920f-1af3bb868494', 'hvac.air-conditioner-installation', 'Air conditioner installation', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7a06-af18-30c454c5988d', '01a0d7b1-1f0a-7c16-a1e7-e01e58706adc', 'painting.wallpaper-installation', 'Wallpaper installation', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7a94-8342-c52b3178c379', '01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical.wiring-repair', 'Wiring repair', 4, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c0a-b4e9-93187df7f14a', '01a0d7b1-1f0a-7703-8dcf-3be82c467559', 'cleaning.move-out-cleaning', 'Move-out cleaning', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c1b-9e32-374186b7a7fa', '01a0d7b1-1f0a-7791-b195-d23843ee1b63', 'carpentry.door-installation', 'Door installation', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c1e-bf71-f437b76097b8', '01a0d7b1-1f0a-7c5c-920f-1af3bb868494', 'hvac.air-conditioner-repair', 'Air conditioner repair', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c4d-ad99-a36aed640510', '01a0d7b1-1f0a-778f-8439-e68c97a67d67', 'handyman.curtain-rod-installation', 'Curtain rod installation', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c57-9f03-c8d2584c5486', '01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical.electrical-diagnostics', 'Electrical diagnostics', 7, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7c60-8fc2-4ed36d440c27', '01a0d7b1-1f0a-7c16-a1e7-e01e58706adc', 'painting.interior-wall-painting', 'Interior wall painting', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7ca1-ba08-bae7466ba31f', '01a0d7b1-1f0a-7703-8dcf-3be82c467559', 'cleaning.regular-home-cleaning', 'Regular home cleaning', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7ce8-8f67-ff413b875ac7', '01a0d7b1-1f0a-7703-8dcf-3be82c467559', 'cleaning.post-renovation-cleaning', 'Post-renovation cleaning', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7d03-a6ab-017152f1b1ec', '01a0d7b1-1f0a-778f-8439-e68c97a67d67', 'handyman.small-home-repairs', 'Small home repairs', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7d36-b58d-f79894e9e156', '01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical.circuit-breaker-panel', 'Circuit breaker panel', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7dc7-bceb-ca4bedb567b2', '01a0d7b1-1f0a-7c16-a1e7-e01e58706adc', 'painting.exterior-painting', 'Exterior painting', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7e02-a70b-8ee03ea6368f', '01a0d7b1-1f0a-7791-b195-d23843ee1b63', 'carpentry.furniture-assembly', 'Furniture assembly', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7e0c-b110-7b6e4a744aab', '01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical.outlet-installation', 'Outlet installation', 1, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7e3d-a4d4-a319945f2500', '01a0d7b1-1f0a-7791-b195-d23843ee1b63', 'carpentry.shelf-installation', 'Shelf installation', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7f27-a689-5fa22e7db705', '01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical.switch-replacement', 'Switch replacement', 3, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7f50-953f-81480ad8d8d0', '01a0d7b1-1f0a-7703-8dcf-3be82c467559', 'cleaning.carpet-cleaning', 'Carpet cleaning', 6, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7f52-a0ac-ac0037304608', '01a0d7b1-1f09-78eb-8617-943b1c0eb217', 'electrical.light-fixture-installation', 'Light fixture installation', 2, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;
INSERT INTO specialists.catalog_services (id, trade_id, key, name, sort_order, is_enabled, created_at, updated_at, deleted_at) VALUES ('01a0d7b1-1f0a-7f6e-8470-57df3cc6a7d7', '01a0d7b1-1f0a-7c5c-920f-1af3bb868494', 'hvac.ventilation-cleaning', 'Ventilation cleaning', 5, true, '2026-09-25 08:31:44.395134+00', NULL, NULL) ON CONFLICT DO NOTHING;


--
-- Data for Name: specialist_payment_methods; Type: TABLE DATA; Schema: specialists; Owner: -
--



--
-- Data for Name: specialist_photos; Type: TABLE DATA; Schema: specialists; Owner: -
--



--
-- Data for Name: specialist_services; Type: TABLE DATA; Schema: specialists; Owner: -
--



--
-- Data for Name: specialist_trades; Type: TABLE DATA; Schema: specialists; Owner: -
--



--
-- PostgreSQL database dump complete
--

\unrestrict workharbor

