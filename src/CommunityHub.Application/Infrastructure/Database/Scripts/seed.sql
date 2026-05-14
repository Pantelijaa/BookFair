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
(-12, 'lazar', 'lazar123', 'Lazar', 'Lazarević', '1998-08-22', 'Citizen');

INSERT INTO country (id, name, label) VALUES
(-1, 'Srbija', 'SRB'),
(-2, 'Hrvatska', 'HRV'),
(-3, 'Bosna i Hercegovina', 'BIH');

INSERT INTO city (id, name, country_id) VALUES
(-1, 'Beograd', -1),
(-2, 'Novi Sad', -1),
(-3, 'Niš', -1),
(-4, 'Zagreb', -2),
(-5, 'Split', -2),
(-6, 'Sarajevo', -3),
(-7, 'Banja Luka', -3);

INSERT INTO address (id, street, number) VALUES
(-1, 'Knez Mihailova', 10),
(-2, 'Bulevar Kralja Aleksandra', 50),
(-3, 'Nemanjina', 20),
(-4, 'Ulica', 30),
(-5, 'Obala', 15);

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
(-10, 'Banjalučka Pivara', -7);

INSERT INTO building(id, manager_id, address_id, neighborhood_id, city_id, number_of_floors) VALUES
(-1, -2, -3, -3, -1, 3),
(-2, -2, -4, -4, -2, 4);


INSERT INTO floor (id, building_id, number) VALUES
(-1, -1, 1),
(-2, -1, 2),
(-3, -1, 3),
(-4, -2, 1),
(-5, -2, 2),
(-6, -2, 3),
(-7, -2, 4);

INSERT INTO apartment(id, floor_id, number) VALUES
(-1, -1, 101),
(-2, -1, 102),
(-3, -2, 201),
(-4, -2, 202),
(-5, -3, 301),
(-6, -3, 302),
(-7, -4, 101),
(-8, -4, 102),
(-9, -5, 201),
(-10, -5, 202),
(-11, -5, 203),
(-12, -6, 301),
(-13, -6, 302),
(-14, -7, 401);

INSERT INTO building_image(id, building_id, url) VALUES
(-1, -1, 'path/to/image1.jpg'),
(-2, -1, 'path/to/image2.jpg'),
(-3, -2, 'path/to/image3.jpg'),
(-4, -2, 'path/to/image4.jpg');

INSERT INTO building_access_request(id, user_id, building_id, apartment_number, created_at, status) VALUES
(-1, -3, -1, 101, '2026-01-15', 'pending'),
(-2, -4, -1, 202, '2026-01-16', 'pending'),
(-3, -3, -1, 101, '2025-12-12', 'rejected'),
(-4, -3, -2, 401, '2025-12-15', 'pending'),
(-5, -3, -2, 301, '2026-01-16', 'pending'),
(-6, -4, -2, 302, '2026-01-18', 'pending'),
(-7, -4, -2, 401, '2026-01-20', 'approved');

INSERT INTO building_membership(id, user_id, building_id, floor_number, apartment_number, join_date) VALUES
(-1, -4, -2, 4, 401, '2026-02-15');

INSERT INTO street(id, name, start_number, end_number) VALUES
(-1, 'Knez Mihailova', 1, 100),
(-2, 'Bulevar Kralja Aleksandra', 10, 150),
(-3, 'Nemanjina', 5, 120),
(-4, 'Ilica', 1, 200),
(-5, 'Obala', 15, 180);

INSERT INTO district(id, coordinator_id, name, description, city_id, budget) VALUES
(-1, -5, 'Vračar', 'Istorijski deo Beograda sa bogatom kulturnom baštinom i znamenitostima.', -1, 500000.00),
(-2, -6, 'Stari Grad', 'Centralna opština sa najbogatijom koncentracijom poslovnih i kulturnih sadržaja.', -1, 450000.00),
(-3, -5, 'Novo Polje', 'Moderniji deo Novog Sada sa razvojnim potencijalom i dobrom infrastrukturom.', -2, 350000.00);

INSERT INTO district_street(district_id, street_id) VALUES
(-1, -1),
(-1, -2),
(-2, -3),
(-2, -4),
(-3, -5);

INSERT INTO district_image(id, district_id, url) VALUES
(-1, -1, 'path/to/district_image1.jpg'),
(-2, -2, 'path/to/district_image2.jpg'),
(-3, -3, 'path/to/district_image3.jpg');

INSERT INTO citizen (id, user_id, address_id, current_district_id) VALUES
(-1, -7, -1, -1),
(-2, -9, -2, -2),
(-3, -10, -3, -3),
(-4, -11, -3, -1),
(-5, -12, -4, -2)
ON CONFLICT (user_id) DO NOTHING;

INSERT INTO district_access_request(id, citizen_id, district_id, created_at, status, rejection_reason) VALUES
(-1, -1, -1, '2026-02-22', 'pending', NULL),
(-2, -2, -2, '2026-02-23', 'pending', NULL),
(-3, -3, -3, '2026-02-24', 'pending', NULL),
(-4, -4, -3, '2026-02-25', 'pending', NULL);


INSERT INTO servicer_service (id, provider_id, name, description, payment_type, city_id) VALUES
(-1, -8, 'Popravka bojlera', 'Dijagnostika i popravka kvarova na bojlerima.', 0, -2),
(-2, -8, 'Montaža klime', 'Montaža i osnovno puštanje klima uređaja u rad.', 1, -2);

INSERT INTO servicer_service_price (id, service_id, amount, valid_from, valid_to) VALUES
(-1, -1, 2500.00, '2026-04-01', '2026-12-31'),
(-2, -2, 18000.00, '2026-04-01', '2026-12-31');

INSERT INTO servicer_service_image (id, service_id, path) VALUES
(-1, -1, 'Images/Services/boiler1.jpg'),
(-2, -2, 'Images/Services/airconditioner1.jpg');

INSERT INTO servicer_forum (id, creator_id, title, description, creation_time, status) VALUES
(-1, -8, 'Šta raditi sa kamencem?', 'Da li imate provereno sredstvo za skidanje kamenca iz bojlera?', '2026-04-10 10:00:00', 0),
(-2, -8, 'Preporuka za montažu klima', 'Koji nosači su vam se pokazali najbolje za spoljne jedinice?', '2026-04-11 09:30:00', 1);

INSERT INTO servicer_forum_comment (id, forum_id, author_id, author_city_id, content, creation_time) VALUES
(-1, -1, -8, -2, 'Ja prvo proverim stepen zapušenosti, pa tek onda biram sredstvo.', '2026-04-10 10:20:00'),
(-2, -1, -8, -2, 'Kod tvrdokornog kamenca se najbolje pokazalo mehaničko čišćenje uz hemiju.', '2026-04-10 11:10:00');

INSERT INTO servicer_comment_reaction (id, comment_id, author_id, type) VALUES
(-1, -1, -8, 0);

INSERT INTO shared_room (id, name, description, floor_id, building_id, rent_type) VALUES
(-1, 'Soba za sastanke', 'Prostrana soba sa stolom i stolicama, idealna za sastanke stanara.', -1, -1, 'OneDay'),
(-2, 'Teretana', 'Opremljena teretana sa spravama za vežbanje i prostorom za kardio trening.', -3, -1, 'MultipleDays'),
(-3, 'Kuhinja', 'Prostrana kuhinja sa modernim aparatima i prostorom za zajedničko kuvanje.', -2, -1, 'OneDay');

INSERT INTO shared_room_booking(id, shared_room_id, booking_period) VALUES
(-1, -1, '[2026-06-06, 2026-06-06]'),
(-2, -1, '[2026-06-07, 2026-06-07]'),
(-3, -2, '[2026-06-05, 2026-06-07]'),
(-4, -2, '[2026-06-08, 2026-06-09]');

-- Membership se mora dodati da bi gradani bili clanovi kvarova za evente i sastanke
INSERT INTO district_membership (id, citizen_id, district_id, join_date) VALUES
(-1, -1, -1, '2024-03-01'),
(-2, -2, -2, '2024-04-15'),
(-3, -3, -3, '2025-06-10'),
(-4, -4, -1, '2026-01-20'),
(-5, -5, -2, '2023-11-05');

-- Dogadjaji u kvartu -1 (Vracar)
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-1, -1, -1, 'Čišćenje parka Tašmajdan', 'Zajednička akcija čišćenja i uređenja parka Tašmajdan.', '2026-07-15', '09:00', '03:00:00', 3, 'Scheduled'),
(-2, -4, -1, 'Sadnja drveća u ulici', 'Sadnja novih sadnica duž Ulice knez Mihailove.', '2026-08-10', '10:00', '02:00:00', 2, 'Preparation'),
(-3, -1, -1, 'Uređenje dečijeg igrališta', 'Farbanje i popravka opreme na dečijem igralištu u kvartu.', '2026-04-01', '08:00', '04:00:00', 4, 'Finished');

-- Dogadjaji u kvartu -2 (Stari Grad)
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-4, -2, -2, 'Čišćenje obalnog pojasa', 'Akcija čišćenja obalnog pojasa uz Savu.', '2026-07-20', '08:00', '03:00:00', 5, 'Preparation'),
(-5, -5, -2, 'Noć muzeja u kvartu', 'Organizacija pratećeg programa za Noć muzeja.', '2026-05-17', '18:00', '05:00:00', 6, 'Cancelled');

-- Stavke za dogadjaj -1
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-1, -1, 'Kese za smeće (10 komada)', -1),
(-2, -1, 'Rukavice', -4),
(-3, -1, 'Metla', -1);

-- Stavke za dogadjaj -2 (nijedna nije preuzeta)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-4, -2, 'Lopate (2 komada)', NULL),
(-5, -2, 'Sadnice (5 komada)', NULL);

-- Stavke za dogadjaj -3 (zavrseni, sve preuzeto)
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-6, -3, 'Farba (crvena)', -1),
(-7, -3, 'Farba (plava)', -4),
(-8, -3, 'Četkice', -1),
(-9, -3, 'Alat za popravku', -4);

-- Stavke za dogadjaj -4
INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-10, -4, 'Kese za smeće (20 komada)', NULL),
(-11, -4, 'Rukavice (10 pari)', NULL),
(-12, -4, 'Grablje', NULL);

-- Prijave za dogadjaj -1 (zakazan, ima min volontera)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-1, -1, -1, NULL),
(-2, -4, -1, NULL),
(-3, -2, -1, NULL);

-- Prijave za dogadjaj -3 (zavrsen, prisustvo zabeleZeno)
INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-4, -1, -3, TRUE),
(-5, -4, -3, TRUE),
(-6, -2, -3, FALSE),
(-7, -5, -3, TRUE);

-- Veze prijava i stavki za dogadjaj -1
INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-1, -1),
(-1, -3),
(-2, -2);

-- Veze prijava i stavki za dogadjaj -3
INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-4, -6),
(-4, -8),
(-5, -7),
(-5, -9);

-- Sastanci kvarta -1
INSERT INTO district_meeting (id, district_id, topic, hold_time, date_range_start, date_range_end, final_date, status) VALUES
(-1, -1, 'Godišnji budžet kvarta za 2026.', '18:00', '2026-06-01', '2026-06-15', '2026-06-10', 'Scheduled'),
(-2, -1, 'Plan uređenja javnih površina', '17:30', '2026-07-01', '2026-07-20', NULL, 'InPreparation');

-- Sastanci kvarta -2
INSERT INTO district_meeting (id, district_id, topic, hold_time, date_range_start, date_range_end, final_date, status) VALUES
(-3, -2, 'Bezbednost u kvartu – predlog mera', '19:00', '2026-06-10', '2026-06-25', NULL, 'InPreparation');

-- Glasovi za sastanak -2 (u pripremi)
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-1, -1, -2, '2026-07-05'),
(-2, -4, -2, '2026-07-10');

-- Glasovi za sastanak -3 (u pripremi)
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-3, -2, -3, '2026-06-15'),
(-4, -5, -3, '2026-06-20');