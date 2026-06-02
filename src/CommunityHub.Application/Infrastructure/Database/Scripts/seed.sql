ALTER TABLE district_meeting ALTER COLUMN subject TYPE character varying(50);

-- ===== KORISNICI =====
INSERT INTO users (id, username, password, name, surname, birthday, role) VALUES
(-1, 'marko', 'marko123', 'Marko', 'Marković', '2000-05-15', 'BuildingManager'),
(-2, 'ana', 'ana123', 'Ana', 'Anić', '1998-08-22', 'BuildingManager'),
(-3, 'petar', 'petar123', 'Petar', 'Petrović', '2001-03-10', 'Resident'),
(-4, 'jovana', 'jovana123', 'Jovana', 'Jovanović', '1999-11-30', 'Resident'),
(-5, 'stefan', 'stefan123', 'Stefan', 'Stefanović', '2002-01-25', 'NeighborhoodCoordinator'),
(-6, 'milica', 'milica123', 'Milica', 'Milić', '2000-07-08', 'NeighborhoodCoordinator'),
(-7, 'nikola', 'nikola123', 'Nikola', 'Nikolić', '1997-12-18', 'Citizen'),
(-8, 'ivana', 'ivana123', 'Ivana', 'Ivanović', '2001-09-05', 'Servicer'),
(-9, 'jovan', 'jovan123', 'Jovan', 'Jovanović', '1993-10-08', 'Citizen'),
(-10, 'milan', 'milan123', 'Milan', 'Milanović', '1994-02-13', 'Citizen'),
(-11, 'ivan', 'ivan123', 'Ivan', 'Ivanović', '1999-05-23', 'Citizen'),
(-12, 'lazar', 'lazar123', 'Lazar', 'Lazarević', '1998-08-22', 'Citizen'),
(-13, 'marija', 'marija123', 'Marija', 'Marjović', '1996-03-20', 'Citizen'),
(-14, 'aleksandar', 'aleksandar123', 'Aleksandar', 'Aleksandrović', '1995-07-14', 'Citizen'),
(-15, 'dragana', 'dragana123', 'Dragana', 'Dragić', '1992-11-09', 'Citizen'),
(-16, 'nemanja', 'nemanja123', 'Nemanja', 'Nemanjić', '1998-06-25', 'Citizen'),
(-17, 'vesna', 'vesna123', 'Vesna', 'Vesić', '1991-09-03', 'Citizen'),
(-18, 'bojan', 'bojan123', 'Bojan', 'Bojić', '1997-02-17', 'Citizen'),
(-19, 'jelena', 'jelena123', 'Jelena', 'Jelenić', '1999-04-12', 'Citizen'),
(-20, 'dejan', 'dejan123', 'Dejan', 'Dejanović', '1994-10-28', 'Citizen'),
(-21, 'snežana', 'snezana123', 'Snežana', 'Snežanić', '1993-05-15', 'Citizen'),
(-22, 'vladimir', 'vladimir123', 'Vladimir', 'Vladimirović', '1990-12-01', 'Citizen'),
(-23, 'andrej', 'andrej123', 'Andrej', 'Andrejović', '1992-07-19', 'Servicer')
ON CONFLICT DO NOTHING;

-- ===== DRZAVE / GRADOVI / ADRESE =====
INSERT INTO country (id, name, label) VALUES
(-1, 'Srbija', 'SRB'),
(-2, 'Hrvatska', 'HRV'),
(-3, 'Bosna i Hercegovina', 'BIH')
ON CONFLICT DO NOTHING;

INSERT INTO city (id, name, country_id) VALUES
(-1, 'Beograd', -1),
(-2, 'Novi Sad', -1),
(-3, 'Niš', -1),
(-4, 'Zagreb', -2),
(-5, 'Split', -2),
(-6, 'Sarajevo', -3),
(-7, 'Banja Luka', -3)
ON CONFLICT DO NOTHING;

INSERT INTO address (id, street, number) VALUES
(-1, 'Knez Mihailova', 10),
(-2, 'Bulevar Kralja Aleksandra', 50),
(-3, 'Nemanjina', 20),
(-4, 'Ulica', 30),
(-5, 'Obala', 15)
ON CONFLICT DO NOTHING;

INSERT INTO neighborhood (id, name, city_id) VALUES
(-1, 'Vračar', -1),
(-2, 'Stari Grad', -1),
(-3, 'Novi Beograd', -1),
(-4, 'Petrovaradin', -2),
(-5, 'Centar', -2),
(-6, 'Medijana', -3),
(-7, 'Centar', -4),
(-8, 'Gripe', -5),
(-9, 'Centar', -6),
(-10, 'Banjalučka Pivara', -7)
ON CONFLICT DO NOTHING;

INSERT INTO building (id, manager_id, address_id, neighborhood_id, city_id, number_of_floors) VALUES
(-1, -2, -3, -3, -1, 3),
(-2, -2, -4, -4, -2, 4)
ON CONFLICT DO NOTHING;

INSERT INTO floor (id, building_id, number) VALUES
(-1, -1, 1), (-2, -1, 2), (-3, -1, 3),
(-4, -2, 1), (-5, -2, 2), (-6, -2, 3), (-7, -2, 4)
ON CONFLICT DO NOTHING;

INSERT INTO apartment (id, floor_id, number) VALUES
(-1, -1, 101), (-2, -1, 102), (-3, -2, 201), (-4, -2, 202), (-5, -3, 301), (-6, -3, 302),
(-7, -4, 101), (-8, -4, 102), (-9, -5, 201), (-10, -5, 202), (-11, -5, 203), (-12, -6, 301),
(-13, -6, 302), (-14, -7, 401)
ON CONFLICT DO NOTHING;

INSERT INTO building_image (id, building_id, url) VALUES
(-1, -1, 'Images/Buildings/building1.jpg'),
(-2, -1, 'Images/Buildingso/building2.jpg'),
(-3, -2, 'Images/Buildingso/building1.jpg'),
(-4, -2, 'Images/Buildings/building2.jpg')
ON CONFLICT DO NOTHING;

INSERT INTO building_access_request (id, user_id, building_id, apartment_number, created_at, status) VALUES
(-1, -3, -1, 101, '2026-01-15', 'pending'),
(-2, -4, -1, 202, '2026-01-16', 'pending'),
(-3, -3, -1, 101, '2025-12-12', 'rejected'),
(-4, -3, -2, 401, '2025-12-15', 'pending'),
(-5, -3, -2, 301, '2026-01-16', 'pending'),
(-6, -4, -2, 302, '2026-01-18', 'pending'),
(-7, -4, -2, 401, '2026-01-20', 'approved')
ON CONFLICT DO NOTHING;

INSERT INTO building_membership (id, user_id, building_id, floor_number, apartment_number, join_date) VALUES
(-1, -4, -2, 4, 401, '2026-02-15')
ON CONFLICT DO NOTHING;

-- ===== ULICE =====
INSERT INTO street (id, name, start_number, end_number) VALUES
(-1, 'Knez Mihailova', 1, 100),
(-2, 'Bulevar Kralja Aleksandra', 10, 150),
(-3, 'Nemanjina', 5, 120),
(-4, 'Ilica', 1, 200),
(-5, 'Obala', 15, 180)
ON CONFLICT DO NOTHING;

-- ===== KVARTOVI =====
INSERT INTO district (id, coordinator_id, name, description, city_id, budget) VALUES
(-1, -5, 'Vračar', 'Istorijski deo Beograda...', -1, 500000.00),
(-2, -6, 'Stari Grad', 'Centralna opština...', -1, 450000.00),
(-3, -5, 'Novo Polje', 'Moderniji deo Novog Sada...', -2, 350000.00)
ON CONFLICT DO NOTHING;

INSERT INTO district_street (district_id, street_id) VALUES
(-1, -1), (-1, -2), (-2, -3), (-2, -4), (-3, -5)
ON CONFLICT DO NOTHING;

-- ===== GRADJANI I CLANSTVA =====
INSERT INTO citizen (id, user_id, address_id, current_district_id) VALUES
(-1, -7, -1, -1), (-2, -9, -2, -2), (-3, -10, -3, -3), (-4, -11, -3, -1), (-5, -12, -4, -2),
(-6, -13, -1, -1), (-7, -14, -2, -2), (-8, -15, -3, -3), (-9, -16, -1, -1), (-10, -17, -2, -2),
(-11, -18, -3, -3), (-12, -19, -1, -1), (-13, -20, -2, -2), (-14, -21, -3, -3), (-15, -22, -1, -1)
ON CONFLICT (user_id) DO NOTHING;

INSERT INTO district_membership (id, citizen_id, district_id, join_date, last_activity_date, is_prominent, is_trusted) VALUES
(-1, -1, -1, '2024-03-01', NULL, FALSE, FALSE),
(-2, -2, -2, '2024-04-15', NULL, FALSE, FALSE),
(-3, -3, -3, '2025-06-10', NULL, FALSE, FALSE),
(-4, -4, -1, '2026-01-20', NULL, FALSE, FALSE),
(-5, -5, -2, '2023-11-05', NULL, FALSE, FALSE),
(-6, -6, -1, '2026-03-01', '2026-05-06', TRUE, FALSE),
(-7, -7, -2, '2026-03-02', '2026-05-04', FALSE, TRUE),
(-8, -8, -3, '2026-03-03', '2026-04-20', FALSE, FALSE),
(-9, -9, -1, '2026-03-04', NULL, TRUE, TRUE),
(-10, -10, -2, '2026-03-05', '2026-04-28', FALSE, FALSE),
(-11, -11, -3, '2026-03-06', '2026-05-01', TRUE, FALSE),
(-12, -12, -1, '2026-03-07', '2026-04-15', FALSE, TRUE),
(-13, -13, -2, '2026-03-08', NULL, FALSE, FALSE),
(-14, -14, -3, '2026-03-09', '2026-04-25', TRUE, TRUE),
(-15, -15, -1, '2026-03-10', '2026-05-07', FALSE, FALSE)
ON CONFLICT DO NOTHING;

INSERT INTO district_access_request (id, citizen_id, district_id, created_at, status, rejection_reason) VALUES
(-1, -1, -1, '2026-02-22', 'pending', NULL),
(-2, -2, -2, '2026-02-23', 'pending', NULL),
(-3, -3, -3, '2026-02-24', 'pending', NULL),
(-4, -4, -3, '2026-02-25', 'pending', NULL),
(-6, -6, -1, '2026-03-01', 'approved', NULL),
(-7, -7, -2, '2026-03-02', 'approved', NULL),
(-15, -15, -1, '2026-03-10', 'approved', NULL)
ON CONFLICT DO NOTHING;

-- ===== SERVISI =====
INSERT INTO servicer_service (id, provider_id, name, description, payment_type, district_id) VALUES
(-1, -8, 'Popravka bojlera', 'Dijagnostika...', 0, -3),
(-2, -8, 'Montaža klime', 'Montaža...', 1, -3),
(-3, -23, 'Vodoinstalaže', 'Popravka i zamena cevi...', 0, -1),
(-4, -23, 'Elektroinstalacije', 'Reparacija el. instalacija...', 1, -1),
(-5, -8, 'Čišćenje prozora', 'Profesionalno čišćenje...', 0, -3),
(-6, -23, 'Maserstvo', 'Relaksaciono i terapijsko masiranje...', 1, -1),
(-7, -8, 'Preuređenje kuće', 'Kompletna renovacija...', 1, -3),
(-8, -23, 'Krovopokrivački radovi', 'Popravka i zamena krova...', 0, -1),
(-9, -8, 'IT podrška', 'Računarski servisi i podrška...', 1, -3),
(-10, -23, 'Obrada drveta', 'Preuređenje nameštaja...', 0, -1),
(-11, -8, 'Frizerski usluge', 'Profesionalna nega kose...', 0, -3),
(-12, -23, 'Vrtlarstvo', 'Uređenje bašte i zelenih površina...', 1, -1)
ON CONFLICT DO NOTHING;

INSERT INTO servicer_service_price (id, service_id, amount, valid_from, valid_to) VALUES
(-1, -1, 2500.00, '2026-04-01', '2026-12-31'),
(-2, -2, 18000.00, '2026-04-01', '2026-12-31'),
(-3,-4,10.0,'2026-04-01','2026-04-18'),
(-4,-4,100.0,'2026-04-19','2026-04-20'),
(-5,-4,1000.0,'2026-04-21','2026-04-22'),
(-6,-4,10000.0,'2026-04-23','2026-04-24')
ON CONFLICT DO NOTHING;

INSERT INTO servicer_forum (id, creator_id, title, description, creation_time, status) VALUES
(-1, -8, 'Šta raditi sa kamencem?', 'Opis...', '2026-04-10 10:00:00', 0)
ON CONFLICT DO NOTHING;

-- ===== ZAJEDNICKE PROSTORIJE =====
INSERT INTO shared_room (id, name, description, floor_id, building_id, rent_type) VALUES
(-1, 'Soba za sastanke', 'Opis...', -1, -1, 'OneDay'),
(-2, 'Teretana', 'Opis...', -3, -1, 'MultipleDays')
ON CONFLICT DO NOTHING;

INSERT INTO shared_room_booking (id, shared_room_id, booking_period) VALUES
(-1, -1, '[2026-06-06, 2026-06-06]'),
(-3, -2, '[2026-06-05, 2026-06-07]')
ON CONFLICT DO NOTHING;

INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-1, -1, -1, 'Čišćenje parka Tašmajdan', '...', '2026-07-15', '09:00', '03:00:00', 3, 'Scheduled'),
(-3, -1, -1, 'Uređenje igrališta', '...', '2026-04-01', '08:00', '04:00:00', 4, 'Finished')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-1, -1, 'Kese za smeće', -1),
(-6, -3, 'Farba (crvena)', -1)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-1, -1, -1, NULL),
(-4, -1, -3, TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-1, -1),
(-4, -6)
ON CONFLICT DO NOTHING;

INSERT INTO district_meeting (id, district_id, subject, hold_time, date_range_start, date_range_end, final_date, status) VALUES
(-1, -1, 'WelcomingNewCitizens', '18:00', '2026-06-01', '2026-06-15', '2026-06-10', 'Scheduled'),
(-2, -1, 'WelcomingNewCitizens', '18:00', '2026-05-19', '2026-06-15', NULL, 'Preparation'),
(-3, -1, 'WelcomingNewCitizens', '18:00', '2026-05-19', '2026-06-15', NULL, 'Preparation'),
(-4, -1, 'WelcomingNewCitizens', '18:00', '2026-05-19', '2026-06-15', NULL, 'Preparation')
ON CONFLICT DO NOTHING;

INSERT INTO shared_room_booking_request (id, shared_room_id, resident_id, booking_period, status) VALUES
(-1, -1, -3, '[2026-06-06, 2026-06-06]', 'Pending'),
(-2, -1, -4, '[2026-06-07, 2026-06-07]', 'Pending'),
(-3, -2, -3, '[2026-06-05, 2026-06-07]', 'Pending'),
(-4, -2, -4, '[2026-06-08, 2026-06-09]', 'Pending'),
(-5, -2, -3, '[2026-06-10, 2026-06-10]', 'Pending')
ON CONFLICT DO NOTHING;

-- ===== OGLASI =====
INSERT INTO advertisement (id, resident_id, building_id, description, start_date, end_date, category, type, status) VALUES
(-1, -3, -1, 'Prodajem bicikl', '2026-06-01', '2026-06-10', 'Moving', 'Offering', 'Active'),
(-2, -3, -1, 'Tražim sobu za iznajmljivanje', '2026-06-05', '2026-06-15', 'Lending', 'Requesting', 'Archived'),
(-3, -4, -2, 'Poklanjam mačku', '2026-06-10', '2026-06-20', 'Lending', 'Requesting', 'Archived'),
(-3, -4, -2, 'Poklanjam mačku', '2026-06-10', '2026-06-20', 'Lending', 'Requesting', 'Archived'),
(-4, -3, -2, 'Tražim pomoć oko selidbe', '2026-06-12', '2026-06-18', 'Moving', 'Requesting', 'Active'),
(-5, -3, -1, 'Poklanjam knjige', '2026-06-15', '2026-06-25', 'Lending', 'Offering', 'Active'),
(-7, -4, -2, 'Nudim usluge čišćenja', '2026-06-25', '2026-07-05', 'Other', 'Offering', 'Active')
ON CONFLICT DO NOTHING;
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-1, -1, -1, '2026-06-10'),
(-2, -1, -2, '2026-05-19'),
(-3, -1, -2, '2026-05-19'),
(-2, -2, -2, '2026-05-20')
ON CONFLICT DO NOTHING;

INSERT INTO time_slot (id, advertisement_id, date, start_time, end_time, is_available) VALUES
(-1, -1, '2026-06-01', '09:00', '10:00', TRUE),
(-2, -1, '2026-06-01', '10:00', '11:00', TRUE),
(-3, -2, '2026-06-05', '08:00', '09:00', TRUE),
(-4, -2, '2026-06-05', '09:00', '10:00', TRUE),
(-5, -7, '2026-06-25', '09:00', '10:00', TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-1,   -1, -1, 'Čišćenje parka Tašmajdan', '...', '2026-07-15', '09:00', '03:00:00', 3, 'Scheduled'),
(-3,   -1, -1, 'Uređenje igrališta', '...', '2026-04-01', '08:00', '04:00:00', 4, 'Finished'),
(-100, -1, -1, 'Sadnja drveća u parku', 'Organizujemo sadnju novih sadnica u parku Tašmajdan. Potrebni su nam volonteri koji će pomoći oko kopanja i sadnje.', '2026-06-20', '10:00', '02:00:00', 3, 'Preparation'),
(-101, -1, -1, 'Čišćenje fasade zgrade', 'Akcija čišćenja i osvežavanja fasade stambene zgrade u ulici Knez Mihailova.', '2026-06-25', '08:00', '04:00:00', 2, 'Scheduled'),
(-102, -1, -1, 'Kvartovski reciklažni dan', 'Prikupljanje i sortiranje reciklabilnog otpada u kvartu.', '2026-05-10', '09:00', '03:00:00', 2, 'Finished'),
(-103, -1, -1, 'Popravka klupe u parku', 'Planirano popravka drvenih klupa, ali nismo skupili dovoljno volontera.', '2026-05-18', '10:00', '02:00:00', 5, 'Canceled'),
(-104, -9, -1, 'Uređenje cvećnjaka',    'Sadnja cveća oko ulaza u zgradu.',         '2026-04-05', '10:00', '02:00:00', 1, 'Finished'),
(-105, -9, -1, 'Bojenje ograde',         'Farbanje metalne ograde u ulici.',         '2026-04-12', '09:00', '03:00:00', 1, 'Finished'),
(-106, -9, -1, 'Krečenje stepeništa',    'Krečenje zajedničkih prostora.',           '2026-04-20', '08:00', '04:00:00', 1, 'Finished'),
(-107, -9, -1, 'Čišćenje podruma',       'Iznošenje starih stvari iz podruma.',      '2026-04-28', '10:00', '03:00:00', 1, 'Finished'),
(-108, -9, -1, 'Popravka brave',         'Popravka ulaznih vrata zgrade.',           '2026-05-05', '11:00', '01:00:00', 1, 'Finished'),
(-109, -9, -1, 'Zamena sijalica',        'Zamena sijalica u hodniku.',               '2026-05-12', '10:00', '01:00:00', 1, 'Finished'),
(-110, -9, -1, 'Montaža table',          'Postavljanje table sa imenima stanara.',   '2026-05-15', '10:00', '01:00:00', 1, 'Finished')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-1,   -1,   'Kese za smeće',    -1),
(-6,   -3,   'Farba (crvena)',   -1),
(-100, -100, 'Ašovi (2 komada)', NULL),
(-101, -100, 'Sadnice (kesice)', -4),
(-102, -100, 'Rukavice',         NULL),
(-103, -100, 'Kante za vodu',    NULL),
(-104, -101, 'Četke za bojenje', -6),
(-105, -101, 'Boja (bela, 5L)',  -9),
(-106, -102, 'Kese za reciklažu',-6),
(-107, -102, 'Rukavice',         -12),
(-108, -103, 'Alat za popravku', NULL),
(-109, -103, 'Lakovi i boje',    NULL),
(-110, -104, 'Cveće',            -9),
(-111, -105, 'Farba',            -9),
(-112, -106, 'Kreč',             -9),
(-113, -107, 'Vreće za smeće',   -9),
(-114, -108, 'Alat',             -9),
(-115, -109, 'Sijalice',         -9),
(-116, -110, 'Tabla',            -9)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-1,   -1,  -1,   NULL),
(-4,   -1,  -3,   TRUE),
(-100, -4,  -100, NULL),
(-101, -6,  -101, NULL),
(-102, -9,  -101, NULL),
(-103, -6,  -102, TRUE),
(-104, -12, -102, FALSE),
(-105, -9,  -104, TRUE),
(-106, -9,  -105, TRUE),
(-107, -9,  -106, TRUE),
(-108, -9,  -107, TRUE),
(-109, -9,  -108, TRUE),
(-110, -9,  -109, TRUE),
(-111, -9,  -110, TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-1,   -1),
(-4,   -6),
(-100, -101),
(-101, -104),
(-102, -105),
(-103, -106),
(-104, -107),
(-105, -110),
(-106, -111),
(-107, -112),
(-108, -113),
(-109, -114),
(-110, -115),
(-111, -116)
ON CONFLICT DO NOTHING;

INSERT INTO users (id, username, password, name, surname, birthday, role) VALUES
-- Nov u kvartu (priključio se nedavno, <1 god)
(-30, 'novi_gradjanin',  'novi123',  'Novi',     'Novković',   '1999-01-10', 'Citizen'),
-- Neaktivan (>1 god, ukupno 2 organizovana/volontirana)
(-31, 'neaktivan1',      'neakt123', 'Neaktivan', 'Neaktivić', '1988-03-15', 'Citizen'),
-- Aktivan (ukupno 7 organizovana/volontirana)
(-32, 'aktivan1',        'aktiv123', 'Aktivan',  'Aktivović',  '1990-06-20', 'Citizen'),
-- Istaknut (ukupno 12 organizovana/volontirana)
(-33, 'istaknut1',       'istaknuti123','Istaknut','Istaknović','1985-09-05', 'Citizen'),
-- Gradjanin od poverenja (ukupno 16 organizovana/volontirana)
(-34, 'poverenje1',      'pover123', 'Poverenje','Poverović',  '1982-12-01', 'Citizen')
ON CONFLICT DO NOTHING;

INSERT INTO citizen (id, user_id, address_id, current_district_id) VALUES
(-30, -30, -1, -1),
(-31, -31, -1, -1),
(-32, -32, -1, -1),
(-33, -33, -1, -1),
(-34, -34, -1, -1)
ON CONFLICT (user_id) DO NOTHING;

INSERT INTO district_membership (id, citizen_id, district_id, join_date, last_activity_date, is_prominent, is_trusted) VALUES
(-30, -30, -1, '2026-02-01', NULL, FALSE, FALSE),
(-31, -31, -1, '2024-01-01', NULL, FALSE, FALSE),
(-32, -32, -1, '2023-06-01', NULL, FALSE, FALSE),
(-33, -33, -1, '2022-01-01', NULL, FALSE, FALSE),
(-34, -34, -1, '2021-01-01', NULL, FALSE, FALSE)
ON CONFLICT DO NOTHING;

-- === Događaji koje organizuje -31 (1 kom) ===
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-200, -31, -1, 'Akcija -31 org #1', 'Čišćenje ulaze', '2025-03-10', '10:00', '02:00:00', 1, 'Finished')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-200, -200, 'Kese za smeće', -31)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-200, -31, -200, TRUE)  -- organizator prisutan
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-200, -200)
ON CONFLICT DO NOTHING;

-- -31 volontira na tuđem eventu (1 kom → ukupno 2)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-201, -31, -104, TRUE)  -- volontira na -104 (org. -9)
ON CONFLICT DO NOTHING;

-- === Događaji koje organizuje -32 (3 kom) ===
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-210, -32, -1, 'Akcija -32 org #1', 'Farbanje ograde', '2025-01-15', '09:00', '03:00:00', 1, 'Finished'),
(-211, -32, -1, 'Akcija -32 org #2', 'Krečenje hodnika', '2025-02-20', '08:00', '04:00:00', 1, 'Finished'),
(-212, -32, -1, 'Akcija -32 org #3', 'Sadnja cveća', '2025-03-25', '10:00', '02:00:00', 1, 'Finished')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-210, -210, 'Farba', -32),
(-211, -211, 'Kreč', -32),
(-212, -212, 'Sadnice', -32)
ON CONFLICT DO NOTHING;

-- Aplikacije organizatora -32 na sopstvenim eventima
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-210, -32, -210, TRUE),
(-211, -32, -211, TRUE),
(-212, -32, -212, TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-210, -210),
(-211, -211),
(-212, -212)
ON CONFLICT DO NOTHING;

-- -32 volontira na 4 tuđa eventa (ukupno org3 + vol4 = 7)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-213, -32, -105, TRUE),
(-214, -32, -106, TRUE),
(-215, -32, -107, TRUE),
(-216, -32, -108, TRUE)
ON CONFLICT DO NOTHING;

-- === Događaji koje organizuje -33 (5 kom) ===
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-220, -33, -1, 'Akcija -33 org #1', 'Čišćenje dvorišta',   '2024-04-10', '09:00', '03:00:00', 1, 'Finished'),
(-221, -33, -1, 'Akcija -33 org #2', 'Popravka klupe',      '2024-05-15', '10:00', '02:00:00', 1, 'Finished'),
(-222, -33, -1, 'Akcija -33 org #3', 'Uređenje žardinjere', '2024-06-20', '09:00', '02:00:00', 1, 'Finished'),
(-223, -33, -1, 'Akcija -33 org #4', 'Zamena sijalica hodnik','2024-07-10','10:00', '01:00:00', 1, 'Finished'),
(-224, -33, -1, 'Akcija -33 org #5', 'Čišćenje podruma',    '2024-08-05', '08:00', '03:00:00', 1, 'Finished')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-220, -220, 'Metla i lopata', -33),
(-221, -221, 'Alat za popravku', -33),
(-222, -222, 'Cveće', -33),
(-223, -223, 'Sijalice', -33),
(-224, -224, 'Vreće za smeće', -33)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-220, -33, -220, TRUE),
(-221, -33, -221, TRUE),
(-222, -33, -222, TRUE),
(-223, -33, -223, TRUE),
(-224, -33, -224, TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-220, -220),
(-221, -221),
(-222, -222),
(-223, -223),
(-224, -224)
ON CONFLICT DO NOTHING;

-- -33 volontira na 7 tuđih evenata (org5 + vol7 = 12)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-225, -33, -104, TRUE),
(-226, -33, -105, TRUE),
(-227, -33, -106, TRUE),
(-228, -33, -107, TRUE),
(-229, -33, -108, TRUE),
(-230, -33, -109, TRUE),
(-231, -33, -110, TRUE)
ON CONFLICT DO NOTHING;

-- === Događaji koje organizuje -34 (7 kom) ===
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-240, -34, -1, 'Akcija -34 org #1', 'Uređenje parka',       '2023-03-10', '09:00', '03:00:00', 1, 'Finished'),
(-241, -34, -1, 'Akcija -34 org #2', 'Bojenje ograde',        '2023-04-15', '09:00', '03:00:00', 1, 'Finished'),
(-242, -34, -1, 'Akcija -34 org #3', 'Sadnja drveća',         '2023-05-20', '10:00', '04:00:00', 1, 'Finished'),
(-243, -34, -1, 'Akcija -34 org #4', 'Krečenje stepeništa',   '2023-06-10', '08:00', '04:00:00', 1, 'Finished'),
(-244, -34, -1, 'Akcija -34 org #5', 'Čišćenje fasade',       '2023-07-05', '08:00', '05:00:00', 1, 'Finished'),
(-245, -34, -1, 'Akcija -34 org #6', 'Reciklažna akcija',     '2023-08-20', '09:00', '03:00:00', 1, 'Finished'),
(-246, -34, -1, 'Akcija -34 org #7', 'Montaža info table',    '2023-09-15', '10:00', '02:00:00', 1, 'Finished')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-240, -240, 'Alat', -34),
(-241, -241, 'Farba', -34),
(-242, -242, 'Sadnice', -34),
(-243, -243, 'Kreč', -34),
(-244, -244, 'Četke', -34),
(-245, -245, 'Kese', -34),
(-246, -246, 'Tabla', -34)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-240, -34, -240, TRUE),
(-241, -34, -241, TRUE),
(-242, -34, -242, TRUE),
(-243, -34, -243, TRUE),
(-244, -34, -244, TRUE),
(-245, -34, -245, TRUE),
(-246, -34, -246, TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-240, -240),
(-241, -241),
(-242, -242),
(-243, -243),
(-244, -244),
(-245, -245),
(-246, -246)
ON CONFLICT DO NOTHING;

-- -34 volontira na 9 tuđih evenata (org7 + vol9 = 16)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-247, -34, -104, TRUE),
(-248, -34, -105, TRUE),
(-249, -34, -106, TRUE),
(-250, -34, -107, TRUE),
(-251, -34, -108, TRUE),
(-252, -34, -109, TRUE),
(-253, -34, -110, TRUE),
(-254, -34, -200, TRUE),
(-255, -34, -210, TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES

-- PREPARATION: 0/3 volontera, 0/3 stavki označeno
(-300, -1, -1,
 'Priprema - nema vol. niti stavki',
 'Događaj u pripremi: niko nije prijavljen i nijedna stavka nije označena.',
 '2026-07-10', '10:00', '03:00:00', 3, 'Preparation'),

-- PREPARATION: 3/3 volontera, ali 2/3 stavki označeno (čeka poslednju stavku)
(-301, -1, -1,
 'Priprema - dovoljno vol., čeka se poslednja stavka',
 'Ima dovoljno prijavljenih volontera, ali jedna stavka sa spiska još nije preuzeta.',
 '2026-07-15', '09:00', '02:00:00', 3, 'Preparation'),

-- PREPARATION: 1/2 volontera, ali sve stavke označene (čeka se još volontera)
(-302, -1, -1,
 'Priprema - sve stavke ok, čekaju se volonteri',
 'Sve stavke sa spiska su preuzete, ali nije dostignut minimalan broj volontera.',
 '2026-07-20', '11:00', '02:00:00', 2, 'Preparation'),

-- SCHEDULED: min vol. ispunjen, sve stavke označene, datum u budućnosti
(-303, -1, -1,
 'Zakazan - uslov ispunjen',
 'Zakazan događaj: minimalan broj volontera prijavljen i sve stavke označene.',
 '2026-07-25', '09:00', '04:00:00', 2, 'Scheduled'),

-- CANCELED: datum je prošao, nije bilo dovoljno volontera 12h pre početka
(-304, -1, -1,
 'Otkazan - nedovoljno volontera',
 'Otkazan jer nisu prijavljeni minimalni volonteri 12h pre događaja.',
 '2026-05-28', '10:00', '03:00:00', 3, 'Canceled'),

-- CANCELED: datum je prošao, nije svaka stavka bila označena 12h pre početka
(-305, -1, -1,
 'Otkazan - neoznačene stavke',
 'Otkazan jer nisu sve stavke sa spiska preuzete 12h pre događaja.',
 '2026-05-29', '10:00', '02:00:00', 1, 'Canceled'),

-- FINISHED: datum i vreme su prošli, organizator beleži prisustvo volontera
(-306, -1, -1,
 'Završen - organizator beleži prisustvo',
 'Završen događaj. Organizator može zabeležiti ko je prisustvovao.',
 '2026-05-25', '09:00', '03:00:00', 2, 'Finished')

ON CONFLICT DO NOTHING;

-- Stavke za događaj -300 (Preparation, nema vol, nema oznaka)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-300, -300, 'Metla i lopata',  NULL),
(-301, -300, 'Kese za smeće',   NULL),
(-302, -300, 'Rukavice',        NULL)
ON CONFLICT DO NOTHING;

-- Stavke za događaj -301 (Preparation: 3/3 vol, 2/3 stavki označeno)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-310, -301, 'Farba bela 5L',    -1),
(-311, -301, 'Četke za farbanje',-4),
(-312, -301, 'Zaštitna folija',  NULL)   -- ova stavka nije preuzeta
ON CONFLICT DO NOTHING;

-- Aplikacije za -301: 3 volontera (min = 3), ima ih dovoljno
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-300, -1,  -301, NULL),
(-301, -4,  -301, NULL),
(-302, -6,  -301, NULL)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-300, -310),
(-301, -311)
ON CONFLICT DO NOTHING;

-- Stavke za događaj -302 (Preparation: 1/2 vol, sve stavke označene)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-320, -302, 'Ašov',     -1),
(-321, -302, 'Rukavice', -9)
ON CONFLICT DO NOTHING;

-- Aplikacije za -302: samo 1 volonter (min = 2, nije dovoljno)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-310, -1, -302, NULL)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-310, -320)
ON CONFLICT DO NOTHING;

-- Stavke za događaj -303 (Scheduled: 2/2 vol, sve stavke označene)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-330, -303, 'Kese za reciklažu', -1),
(-331, -303, 'Markeri',           -6)
ON CONFLICT DO NOTHING;

-- Aplikacije za -303: 2 volontera (min = 2 ✓)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-320, -1, -303, NULL),
(-321, -6, -303, NULL)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-320, -330),
(-321, -331)
ON CONFLICT DO NOTHING;

-- Stavke za događaj -304 (Canceled: nedovoljno vol - bio je min=3, prijavilo se 1)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-340, -304, 'Alat za popravku', -1),
(-341, -304, 'Boja',             NULL)
ON CONFLICT DO NOTHING;

-- Samo 1 volonter prijavljen (min = 3 → otkazan)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-330, -1, -304, NULL)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-330, -340)
ON CONFLICT DO NOTHING;

-- Stavke za događaj -305 (Canceled: 1/1 vol, ali stavka nije bila označena)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-350, -305, 'Kreč',              -1),
(-351, -305, 'Četke za kreč',     NULL)  -- ova stavka nije bila preuzeta
ON CONFLICT DO NOTHING;

-- 1 volonter (min=1 ✓ vol), ali stavka -351 nije označena → otkazan
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-340, -1, -305, NULL)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-340, -350)
ON CONFLICT DO NOTHING;

-- Stavke za događaj -306 (Finished: 3/2 vol, sve označene, beleženje prisustva)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-360, -306, 'Vreće za smeće',    -1),
(-361, -306, 'Rukavice',          -6)
ON CONFLICT DO NOTHING;

-- 3 volontera (min=2 ✓), organizator beleži prisustvo
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-350, -1,  -306, TRUE),   -- bio prisutan
(-351, -6,  -306, FALSE),  -- nije bio prisutan
(-352, -9,  -306, TRUE)    -- bio prisutan
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-350, -360),
(-351, -361)
ON CONFLICT DO NOTHING;

INSERT INTO district_meeting (id, district_id, subject, hold_time, date_range_start, date_range_end, final_date, status) VALUES

-- PRIPREMA: opseg počinje 2026-06-10 → danas je 2026-05-31 → >24h, glasanje MOGUĆE
(-200, -1, 'WelcomingNewCitizens',       '18:00',
    '2026-06-10', '2026-06-25', NULL, 'Preparation'),

-- PRIPREMA: opseg počinje 2026-06-01 → danas je 2026-05-31, razlika <24h → glasanje BLOKIRANO
-- (date_range_start = sutra ujutru = 2026-06-01, hold_time 08:00 → za <24h)
(-201, -1, 'MotivatingInactiveCitizens', '08:00',
    '2026-06-01', '2026-06-10', NULL, 'Preparation'),

-- ZAKAZAN: ima final_date, prikazuje se umesto opsega
(-202, -1, 'WelcomingNewCitizens',       '19:00',
    '2026-06-05', '2026-06-20', '2026-06-12', 'Scheduled'),

-- PRIPREMA: opseg počinje 2026-07-01 → glasanje moguće, više glasova za različite datume
(-203, -1, 'MotivatingInactiveCitizens', '17:30',
    '2026-07-01', '2026-07-15', NULL, 'Preparation'),

-- CANCELED: otkazan sastanak
(-204, -1, 'WelcomingNewCitizens',       '10:00',
    '2026-04-01', '2026-04-10', NULL, 'Canceled')

ON CONFLICT DO NOTHING;

-- Glasovi za -200 (moguće glasanje)
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-200, -1,  -200, '2026-06-12'),
(-201, -4,  -200, '2026-06-15'),
(-202, -6,  -200, '2026-06-12')   -- -1 i -6 glasaju za isti datum
ON CONFLICT DO NOTHING;

-- Glasovi za -201 (glasanje blokirano - ovi glasovi su postavljeni PRE roka)
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-210, -1, -201, '2026-06-03'),
(-211, -9, -201, '2026-06-05')
ON CONFLICT DO NOTHING;

-- Glasovi za -202 (zakazan - final_date = 2026-06-12)
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-220, -1,  -202, '2026-06-12'),
(-221, -4,  -202, '2026-06-12'),
(-222, -6,  -202, '2026-06-10')
ON CONFLICT DO NOTHING;

-- Glasovi za -203 (priprema, ima dosta glasova za prikaz)
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-230, -1,  -203, '2026-07-05'),
(-231, -4,  -203, '2026-07-08'),
(-232, -6,  -203, '2026-07-05'),
(-233, -9,  -203, '2026-07-10'),
(-234, -12, -203, '2026-07-05')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-260, -6, -1, NULL),
(-261, -9, -1, NULL)
ON CONFLICT DO NOTHING;

INSERT INTO problem(id, reporter_id, building_id, description, priority_level, created_at, status) VALUES
(-1, -3, -1, 'Problem sa liftom', 'Low', '2026-06-01', 'Unresolved'),
(-2, -4, -1, 'Problem sa grejanjem', 'High', '2026-06-02', 'Resolved'),
(-3, -3, -1, 'Problem sa vodom', 'Medium', '2026-06-03', 'OptionallyResolved'),
(-4, -3, -2, 'Problem sa prozorima', 'Low', '2026-06-04', 'Unresolved'),
(-5, -4, -2, 'Problem sa strujom', 'High', '2026-06-05', 'Resolved'),
(-6, -3, -2, 'Problem sa parkiranjem', 'Medium', '2026-06-06', 'OptionallyResolved'),
(-7, -4, -1, 'Problem sa buđavim zidovima', 'Low', '2026-06-07', 'Unresolved'),
(-8, -3, -1, 'Problem sa bukom', 'Medium', '2026-06-08', 'Unresolved');

-- ===== GRADSKI OBJEKTI =====
INSERT INTO city_object (id, name, description, district_id, vote_count, last_visit_date) VALUES
(-1, 'Park Tašmajdan', 'Veliki javni park sa sportskim terenima', -1, 5, '2026-05-06'),
(-2, 'Trg Republike', 'Centralni gradski trg', -1, 3, '2026-05-05'),
(-3, 'Biblioteka Vračar', 'Javna biblioteka u kvartu Vračar', -1, 8, '2026-05-07'),
(-4, 'Osnovna škola Branko Radičević', 'Gradska osnovna škola', -2, 2, '2026-05-04')
ON CONFLICT DO NOTHING;

INSERT INTO city_object_vote (id, citizen_id, city_object_id, voted_at) VALUES
(-1, -1, -1, '2026-05-06 10:00:00'),
(-2, -4, -1, '2026-05-06 11:30:00'),
(-3, -6, -1, '2026-05-06 12:00:00'),
(-4, -9, -2, '2026-05-05 14:00:00'),
(-5, -12, -3, '2026-05-07 09:00:00'),
(-6, -1, -3, '2026-05-07 10:00:00'),
(-7, -4, -3, '2026-05-07 15:00:00'),
(-8, -6, -3, '2026-05-07 16:00:00')
ON CONFLICT DO NOTHING;

INSERT INTO city_object_reservation (id, city_object_id, district_id, reservation_date_start, reservation_date_end, created_at) VALUES
(-1, -1, -1, '2026-06-01', '2026-06-05', '2026-05-25 08:00:00'),
(-2, -1, -1, '2026-06-15', '2026-06-20', '2026-05-28 10:30:00'),
(-3, -3, -1, '2026-07-01', '2026-07-10', '2026-06-15 14:00:00'),
(-4, -2, -1, '2026-06-10', '2026-06-10', '2026-05-30 09:00:00')
ON CONFLICT DO NOTHING;

-- ===== RECENZIJE KOORDINATORA =====
-- Dodajemo 'id' kolonu i eksplicitne negativne vrednosti da prate ostatak baze
INSERT INTO coordinator_review (id, citizen_id, district_id, rating, explanation, created_at, report_count, is_removed)
VALUES
    (-1, -1, -1, 5, NULL,                         NOW() - INTERVAL '10 days', 0, FALSE),
    (-2, -2, -1, 4, NULL,                         NOW() - INTERVAL '8 days',  0, FALSE),
    (-3, -3, -1, 2, 'Koordinator nije dostupan.', NOW() - INTERVAL '5 days',  0, FALSE)
ON CONFLICT (id) DO NOTHING;

-- Sinhronizacija sekvence za auto-increment nakon ručnog unosa negativnih ID-jeva
SELECT setval(pg_get_serial_sequence('coordinator_review', 'id'), COALESCE((SELECT MAX(ABS(id)) FROM coordinator_review), 1) + 1); 
-- ===== DONACIJE =====
INSERT INTO donation (id, citizen_id, district_id, amount, category, donated_at)
VALUES
    (-1, -1, -1, 5000.00,  'ParkArrangement',  NOW() - INTERVAL '30 days'),
    (-2, -2, -1, 3000.00,  'Lighting',         NOW() - INTERVAL '20 days'),
    (-3, -3, -1, 1500.00,  'Cleanliness',      NOW() - INTERVAL '10 days'),
    (-4, -1, -1, 2000.00,  'Greenery',         NOW() - INTERVAL '5 days')
ON CONFLICT (id) DO NOTHING;
 
-- Ažuriranje budžeta kvarta
UPDATE district SET budget = (
    SELECT COALESCE(SUM(amount), 0) FROM donation WHERE district_id = -1
) WHERE id = -1;
 
-- ===== TROŠKOVI KVARTA =====
-- Ovde je dodata kolona 'id' i popravljena reč 'description' koja je bila odsečena
INSERT INTO district_expense (id, district_id, amount, category, description, recorded_at)
VALUES
    (-1, -1, 2000.00, 'ParkArrangement', 'Sadnja cveća i uređenje centralnog parka.',  NOW() - INTERVAL '15 days'),
    (-2, -1, 1200.00, 'Lighting',        'Zamena neispravnih sijalica na uličnoj rasveti.', NOW() - INTERVAL '5 days')
ON CONFLICT (id) DO NOTHING;

-- ============================================================
-- SEED: Gradski objekti (4.6)
-- Pokriva: lista, glasanje, broj glasova, datum poslednjeg obilaska,
--          mesečna/godišnja statistika, istorija rezervacija
-- Koristi: district -1 (Vračar), district -2 (Stari Grad)
--          citizens u kvartu -1: -1,-4,-6,-9,-12,-15,-30,-31,-32,-33,-34
--          citizens u kvartu -2: -2,-5,-7,-10,-13
-- ============================================================

INSERT INTO city_object (id, name, description, district_id, vote_count, last_visit_date) VALUES
-- Vračar (-1): 4 objekta
(-1, 'Botanička bašta',       'Zelena oaza u srcu Vračara sa bogatom zbirkom biljaka.',     -1, 6,  NOW() - INTERVAL '15 days'),
(-2, 'Sportski centar Vračar','Moderan centar sa bazenima, teretanom i sportskim salama.',  -1, 3,  NOW() - INTERVAL '45 days'),
(-3, 'Gradska biblioteka',    'Biblioteka sa čitaonicom i digitalnim arhivom.',              -1, 5,  NULL),
(-4, 'Eko park',              'Novoizgrađen park namenjen ekološkoj edukaciji.',              -1, 0,  NULL),
-- Stari Grad (-2): 2 objekta
(-5, 'Kalemegdan',            'Tvrđava i park sa pogledom na ušće Save i Dunava.',           -2, 5,  NOW() - INTERVAL '7 days'),
(-6, 'Etnografski muzej',     'Muzej koji čuva tradiciju i kulturu Srbije.',                 -2, 2,  NOW() - INTERVAL '60 days')
ON CONFLICT (id) DO NOTHING;

-- ============================================================
-- Glasovi (UNIQUE citizen+object)
-- ============================================================
INSERT INTO city_object_vote (id, citizen_id, city_object_id, voted_at) VALUES
-- Botanička bašta (-1): 6 glasova
(-1,  -1,  -1, NOW() - INTERVAL '20 days'),
(-2,  -4,  -1, NOW() - INTERVAL '19 days'),
(-3,  -6,  -1, NOW() - INTERVAL '18 days'),
(-4,  -9,  -1, NOW() - INTERVAL '17 days'),
(-5,  -12, -1, NOW() - INTERVAL '16 days'),
(-6,  -15, -1, NOW() - INTERVAL '15 days'),
-- Sportski centar (-2): 3 glasa
(-7,  -1,  -2, NOW() - INTERVAL '10 days'),
(-8,  -4,  -2, NOW() - INTERVAL '9 days'),
(-9,  -6,  -2, NOW() - INTERVAL '8 days'),
-- Gradska biblioteka (-3): 5 glasova
(-10, -1,  -3, NOW() - INTERVAL '30 days'),
(-11, -4,  -3, NOW() - INTERVAL '29 days'),
(-12, -6,  -3, NOW() - INTERVAL '28 days'),
(-13, -9,  -3, NOW() - INTERVAL '27 days'),
(-14, -12, -3, NOW() - INTERVAL '26 days'),
-- Kalemegdan (-5): 5 glasova (citizens u kvartu -2)
(-15, -2,  -5, NOW() - INTERVAL '15 days'),
(-16, -5,  -5, NOW() - INTERVAL '14 days'),
(-17, -7,  -5, NOW() - INTERVAL '13 days'),
(-18, -10, -5, NOW() - INTERVAL '12 days'),
(-19, -13, -5, NOW() - INTERVAL '11 days'),
-- Etnografski muzej (-6): 2 glasa
(-20, -2,  -6, NOW() - INTERVAL '5 days'),
(-21, -5,  -6, NOW() - INTERVAL '4 days')
ON CONFLICT (id) DO NOTHING;

-- ============================================================
-- Rezervacije (obilasci)
-- Pokriva: istorija po objektu; mesečna statistika (maj 2026);
--          godišnja (2026); starije za kontrast (2025)
-- ============================================================
INSERT INTO city_object_reservation (id, city_object_id, district_id, reservation_date, created_at) VALUES
-- Botanička bašta, Vračar -- posećena 3x u 2026, 1x u 2025
(-1,  -1, -1, '2026-05-15', NOW() - INTERVAL '17 days'),
(-2,  -1, -1, '2026-03-20', NOW() - INTERVAL '73 days'),
(-3,  -1, -1, '2026-01-08', NOW() - INTERVAL '144 days'),
(-4,  -1, -1, '2025-11-12', NOW() - INTERVAL '202 days'),

-- Sportski centar, Vračar -- posećen 2x u 2026
(-5,  -2, -1, '2026-05-20', NOW() - INTERVAL '12 days'),
(-6,  -2, -1, '2026-02-14', NOW() - INTERVAL '108 days'),

-- Gradska biblioteka (-3) -- nikad posećena, nema rezervacija

-- Kalemegdan, Stari Grad -- posećen 3x u maju 2026
(-7,  -5, -2, '2026-05-25', NOW() - INTERVAL '7 days'),
(-8,  -5, -2, '2026-05-10', NOW() - INTERVAL '22 days'),
(-9,  -5, -2, '2026-05-01', NOW() - INTERVAL '31 days'),
(-10, -5, -2, '2026-03-10', NOW() - INTERVAL '83 days'),

-- Etnografski muzej, Stari Grad
(-11, -6, -2, '2026-04-03', NOW() - INTERVAL '59 days'),
(-12, -6, -2, '2025-12-20', NOW() - INTERVAL '163 days')
ON CONFLICT (id) DO NOTHING;

-- Sinhronizacija sekvenci za auto-increment
SELECT setval(pg_get_serial_sequence('city_object', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM city_object), 1) + 1);
SELECT setval(pg_get_serial_sequence('city_object_vote', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM city_object_vote), 1) + 1);
SELECT setval(pg_get_serial_sequence('city_object_reservation', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM city_object_reservation), 1) + 1);