INSERT INTO users (id, username, password, name, surname, birthday, role) VALUES
(-1, 'marko', 'marko123', 'Marko', 'Marković', '2000-05-15', 'building_manager'),
(-2, 'ana', 'ana123', 'Ana', 'Anić', '1998-08-22', 'building_manager'),
(-3, 'petar', 'petar123', 'Petar', 'Petrović', '2001-03-10', 'resident'),
(-4, 'jovana', 'jovana123', 'Jovana', 'Jovanović', '1999-11-30', 'resident'),
(-5, 'stefan', 'stefan123', 'Stefan', 'Stefanović', '2002-01-25', 'neighborhood_coordinator'),
(-6, 'milica', 'milica123', 'Milica', 'Milić', '2000-07-08', 'neighborhood_coordinator'),
(-7, 'nikola', 'nikola123', 'Nikola', 'Nikolić', '1997-12-18', 'citizen'),
(-8, 'ivana', 'ivana123', 'Ivana', 'Ivanović', '2001-09-05', 'servicer');

INSERT INTO posts (id, title, content, created_at, user_id) VALUES
(-1, 'Moj prvi post', 'Ovo je moj prvi post na platformi!', '2024-01-15 10:30:00', -1),
(-2, 'Zanimljiv dan', 'Danas sam imao vrlo zanimljiv dan na fakultetu.', '2024-01-17 09:15:00', -1),
(-3, 'Programiranje', 'Učim C# i WPF, jako je interesantno!', '2024-01-20 14:30:00', -1),
(-4, 'Dobrodošli', 'Drago mi je što sam ovde.', '2024-01-16 14:20:00', -2),
(-5, 'Vikend planovi', 'Šta planirate za vikend?', '2024-01-19 16:00:00', -2),
(-6, 'Nova knjiga', 'Počela sam da čitam novu knjigu o programiranju.', '2024-01-22 11:00:00', -2),
(-7, 'Nova tema', 'Želim da podelim nešto interesantno o bazama podataka.', '2024-01-18 11:45:00', -3),
(-8, 'SQL je moćan', 'SQL je neverovatno moćan jezik za rad sa podacima.', '2024-01-21 10:00:00', -3),
(-9, 'Postgres', 'Postgres je odličan sistem za upravljanje bazama.', '2024-01-23 15:30:00', -3),
(-10, 'Učenje programiranja', 'Programiranje je fascinantno!', '2024-01-20 08:30:00', -4),
(-11, 'Moj projekat', 'Radim na zanimljivom projektu.', '2024-01-22 13:15:00', -4),
(-12, 'Pozdrav svima', 'Zdravo svima iz zajednice!', '2024-01-21 12:00:00', -5),
(-13, 'Sport', 'Volim da trčim ujutru pre posla.', '2024-01-23 07:00:00', -5),
(-14, 'Muzika', 'Slušam jazz muziku dok programiram.', '2024-01-24 18:30:00', -5),
(-15, 'Moje iskustvo', 'Delim svoje iskustvo sa bazama podataka.', '2024-01-22 15:30:00', -6),
(-16, 'Kafa', 'Najbolja kafa je ujutru!', '2024-01-24 08:00:00', -6),
(-17, 'Fudbal', 'Volim da gledam fudbal vikendom.', '2024-01-21 16:00:00', -7),
(-18, 'Putovanje', 'Planiram putovanje na more.', '2024-01-24 12:00:00', -7),
(-19, 'Film', 'Pogledala sam odličan film sinoć.', '2024-01-22 20:00:00', -8),
(-20, 'Trening', 'Redovno treniram u teretani.', '2024-01-25 06:30:00', -8);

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
(-4, 'Ilica', 30),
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
(-1, -1, -1, -1, -1, 2),
(-2, -2, -2, -2, -1, 3),
(-3, -1, -3, -3, -1, 3),
(-4, -2, -4, -4, -2, 4);

INSERT INTO floor (id, building_id, number) VALUES
(-1, -1, 1),
(-2, -1, 2),
(-3, -2, 1),
(-4, -2, 2),
(-5, -2, 3),
(-6, -3, 1),
(-7, -3, 2),
(-8, -3, 3),
(-9, -4, 1),
(-10, -4, 2),
(-11, -4, 3),
(-12, -4, 4);

INSERT INTO apartment(id, floor_id, number) VALUES
(-1, -1, 101),
(-2, -1, 102),
(-3, -2, 201),
(-4, -2, 202),
(-5, -3, 301),
(-6, -3, 302),
(-7, -4, 401),
(-8, -4, 402),
(-9, -5, 501),
(-10, -5, 502),
(-11, -6, 601),
(-12, -6, 602);

INSERT INTO building_image(id, building_id, url) VALUES
(-1, -1, 'path/to/image1.jpg'),
(-2, -2, 'path/to/image2.jpg'),
(-3, -3, 'path/to/image3.jpg'),
(-4, -4, 'path/to/image4.jpg');

INSERT INTO building_access_request(id, user_id, building_id, apartment_number, created_at, status) VALUES
(-1, -3, -1, 101, '2026-01-15', 'pending'),
(-2, -3, -2, 102, '2026-01-16', 'approved'),
(-3, -4, -2, 202, '2026-01-18', 'pending');

INSERT INTO building_membership(id, user_id, building_id, floor_number, apartment_number, join_date) VALUES
(-1, -3, -2, 1, 102, '2026-02-15');