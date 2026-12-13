# Dockerizált Quiz Alkalmazás

Ez a projekt egy teljes mértékben konténerizált (Docker) webes kvízalkalmazás, amelyhez egy különálló **Windows Forms adminisztrációs felület** is tartozik a kérdések és a rendszer kezeléséhez.

## 🏗️ Rendszerarchitektúra és Szolgáltatások

A rendszer a `docker-compose.yml` alapján az alábbi négy konténerből áll, amelyek egy közös (`webnet-test`) hálózaton kommunikálnak:

| Szolgáltatás | Konténer név | Port(ok) | Leírás | 
| ----- | ----- | ----- | ----- | 
| **Web (`web`)** | `web-test` | `8787:80` | A PHP alapú webes felület (`./web_service`). | 
| **Adatbázis (`db`)** | `db-test` | `3307:3306` | MySQL adatbázis szerver (`./db_service`) healthcheck ellenőrzéssel. | 
| **phpMyAdmin** | `phpmyadmin-test` | `8282:80` | Webes adatbázis-kezelő felület. | 
| **Nginx Proxy Manager** | `nginx-proxy-manager-test` | `8080:80`, `81:81`, `8443:443` | Reverse proxy és SSL tanúsítvány kezelő. | 

## 📋 Előfeltételek

* [Docker](https://www.docker.com/) és [Docker Compose](https://docs.docker.com/compose/) telepítve.
* Git (a repozitórium klónozásához).
* Windows környezet (a Windows Forms admin alkalmazás futtatásához).

## 🚀 Telepítés és Beállítás Lépésről Lépésre

### 1. Repozitórium klónozása

```bash
git clone <REPOZITORIUM_URL>
cd <PROJEKT_MAPPA>
```

### 2. Docker Volume létrehozása

Az adatbázis adatainak perzisztens tárolásához egy külső (`external`) Docker volume szükséges. Hozd létre az alábbi paranccsal a konténerek indítása előtt:

```bash
docker volume create sajat_db_tarhely-test
```

### 3. Környezeti változók (`.env`) beállítása

Másold le a minta fájlt `.env` néven, és töltsd ki a saját adataiddal (adatbázis belépési adatok, healthcheck felhasználó stb.):

```bash
cp .env_sample .env
```

### 4. Webszolgáltatás (`./web_service`) konfigurálása

* **Érzékeny adatok beállítása:** Készíts másolatot a konfigurációs fájlról, majd add meg benne a szükséges adatokat:

  ```bash
  cp web_service/php_confog_sample.php web_service/php_confog.php
  ```

* **PHPMailer telepítése:** A levelezési funkciók működéséhez töltsd le a **PHPMailer** csomagot külső függőségként, és helyezd el a `web_service` mappán belül (vagy telepítsd Composer segítségével a `web_service` könyvtárban).

### 5. Adatbázis (`./db_service`) előkészítése

A repozitóriumban csak az adatbázis szerkezetét tartalmazó `db_final_sample.sql` található meg. Hozd létre belőle a végleges fájlt a betöltéshez:

```bash
cp db_service/db_final_sample.sql db_service/db_final.sql
```

*(Opcionális: itt töltheted fel a saját kezdőadataiddal a fájlt).*

### 6. Rendszer indítása

Indítsd el a konténereket a háttérben:

```bash
docker-compose up -d --build
```

## 🖥️ Windows Forms Admin Alkalmazás Beállítása

A kvíz tartalmának kezeléséhez egy különálló Windows Forms asztali alkalmazás tartozik. Ahhoz, hogy az admin felület csatlakozni tudjon a konténerben futó MySQL adatbázishoz (a `3307`-es porton keresztül), létre kell hozni egy megfelelő jogosultságokkal rendelkező admin szerepkört (`ROLE`) és felhasználót.

Lépj be a MySQL konténerbe:

```bash
docker exec -it db-test mysql -u root -p
```

Futtasd az alábbi SQL parancsokat (cseréld le a `'Valaki'` és `'egySajátJelszó'` értékeket a saját adataidra):

```sql
-- 1. Admin role létrehozása és jogosultságok kiosztása
CREATE ROLE 'db_admin_role';
GRANT ALL PRIVILEGES ON *.* TO 'db_admin_role' WITH GRANT OPTION;
GRANT ALL PRIVILEGES ON db_final.* TO 'db_admin_role';

-- 2. Admin felhasználó létrehozása és a role hozzárendelése
CREATE USER 'Valaki'@'%' IDENTIFIED BY 'egySajátJelszó';
GRANT 'db_admin_role' TO 'Valaki'@'%' WITH ADMIN OPTION;
SET DEFAULT ROLE 'db_admin_role' TO 'Valaki'@'%';

-- 3. Jogosultságok érvényesítése
FLUSH PRIVILEGES;
```

## 🌐 Elérési Útvonalak

A sikeres indítás után a szolgáltatások az alábbi címeken érhetők el:

* **Quiz Webalkalmazás:** `http://localhost:8787`
* **phpMyAdmin:** `http://localhost:8282`
* **Nginx Proxy Manager (Admin):** `http://localhost:81`
* **Adatbázis port (külső eléréshez / WinForms apphoz):** `localhost:3307`
* **Külső elérés:** Reverse proxy beállításával saját domain nevet (külső URL-t) is használhatsz.